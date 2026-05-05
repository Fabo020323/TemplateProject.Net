using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;

namespace DConceptos_APK.Infrastructure.Services;

/// <summary>
/// Implementación del servicio de almacenamiento en MinIO.
/// Gestiona la subida, descarga y eliminación de archivos (imágenes, videos, documentos).
/// </summary>
public class MinioService : IMinioService
{
    private readonly IMinioClient _minioClient;
    private readonly MinioOptions _options;
    private readonly ILogger<MinioService> _logger;

    public MinioService(
        IOptions<MinioOptions> options,
        ILogger<MinioService> logger)
    {
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _logger.LogInformation("🔧 Configurando MinIO:");
        _logger.LogInformation("   - Endpoint: {Endpoint}", _options.Endpoint);
        _logger.LogInformation("   - Port: {Port}", _options.Port);
        _logger.LogInformation("   - Bucket: {Bucket}", _options.Bucket);
        _logger.LogInformation("   - UseSSL: {UseSSL}", _options.UseSSL);
        _logger.LogInformation("   - AccessKey: {AccessKey}...", 
            _options.AccessKey?.Substring(0, Math.Min(8, _options.AccessKey?.Length ?? 0)));

        // Configurar cliente de MinIO CON puerto explícito
        _minioClient = new MinioClient()
            .WithEndpoint(_options.Endpoint, _options.Port)
            .WithCredentials(_options.AccessKey, _options.SecretKey)
            .WithSSL(_options.UseSSL)
            .Build();

        _logger.LogInformation(
            "✅ MinioService inicializado. Endpoint: {Endpoint}:{Port}, Bucket: {Bucket}, SSL: {UseSSL}",
            _options.Endpoint, _options.Port, _options.Bucket, _options.UseSSL);
    }

    /// <inheritdoc/>
    public async Task<string> UploadFileAsync(
        string fileName,
        Stream fileStream,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        return await UploadFileAsync(string.Empty, fileName, fileStream, contentType, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<string> UploadFileAsync(
        string folderPath,
        string fileName,
        Stream fileStream,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(fileName));

            if (fileStream == null || fileStream.Length == 0)
                throw new ArgumentException("El stream del archivo no puede estar vacío.", nameof(fileStream));

            if (string.IsNullOrWhiteSpace(contentType))
                throw new ArgumentException("El tipo de contenido no puede estar vacío.", nameof(contentType));

            _logger.LogInformation(
                "📤 Iniciando subida de archivo: {FileName} ({Size} bytes)",
                fileName, fileStream.Length);

            // NO validar conexión antes de subir - puede causar problemas de permisos
            // La subida misma validará la conexión

            // Validar tamaño máximo (100MB para videos, 10MB para imágenes)
            const long maxImageSize = 10 * 1024 * 1024; // 10MB
            const long maxVideoSize = 100 * 1024 * 1024; // 100MB
            
            var maxSize = contentType.StartsWith("video/") ? maxVideoSize : maxImageSize;
            if (fileStream.Length > maxSize)
            {
                throw new ArgumentException(
                    $"El archivo excede el tamaño máximo permitido de {maxSize / (1024 * 1024)}MB.",
                    nameof(fileStream));
            }

            // Validar tipo de contenido permitido
            var allowedTypes = new[] 
            { 
                "image/jpeg", "image/png", "image/webp", "image/gif",
                "video/mp4", "video/quicktime", "video/x-msvideo", "video/webm"
            };

            if (!allowedTypes.Contains(contentType.ToLowerInvariant()))
            {
                throw new ArgumentException(
                    $"Tipo de contenido no permitido: {contentType}. Tipos permitidos: {string.Join(", ", allowedTypes)}",
                    nameof(contentType));
            }

            // Asegurar que el bucket existe
            await EnsureBucketExistsAsync(cancellationToken);

            // Construir el nombre del objeto con la ruta
            var objectName = string.IsNullOrWhiteSpace(folderPath)
                ? fileName
                : $"{folderPath.TrimEnd('/')}/{fileName}";

            // Sanitizar el nombre del objeto (remover caracteres peligrosos)
            objectName = SanitizeObjectName(objectName);

            _logger.LogInformation(
                "🎯 Subiendo a: {ObjectName}",
                objectName);

            // Resetear posición del stream
            if (fileStream.CanSeek)
                fileStream.Position = 0;

            // Subir archivo a MinIO
            var putObjectArgs = new PutObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            await _minioClient.PutObjectAsync(putObjectArgs, cancellationToken);

            _logger.LogInformation("✅ Subida exitosa: {ObjectName}", objectName);

            // Verificar que el archivo existe después de subirlo
            var exists = await FileExistsAsync(objectName, cancellationToken);
            _logger.LogInformation("🔍 Archivo existe después de subir: {Exists}", exists);

            if (!exists)
            {
                throw new Exception("El archivo no se guardó correctamente en MinIO");
            }

            // Retornar solo el objectName, no la URL completa
            return objectName;
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex, 
                "❌ Error de MinIO al subir archivo. FileName: {FileName}, FolderPath: {FolderPath}. Error: {Message}",
                fileName, folderPath, ex.Message);
            
            if (ex.Message.Contains("XML") || ex.Message.Contains("document"))
            {
                throw new InvalidOperationException(
                    $"Error de conectividad con MinIO. Verifica la configuración del endpoint y credenciales. Error original: {ex.Message}", 
                    ex);
            }
            
            throw new InvalidOperationException($"Error al subir archivo a MinIO: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "❌ Error inesperado al subir archivo. FileName: {FileName}, FolderPath: {FolderPath}",
                fileName, folderPath);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<Stream> DownloadFileAsync(
        string objectName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(objectName))
                throw new ArgumentException("El nombre del objeto no puede estar vacío.", nameof(objectName));

            _logger.LogInformation(
                "Descargando archivo de MinIO. Bucket: {Bucket}, ObjectName: {ObjectName}",
                _options.Bucket, objectName);

            var memoryStream = new MemoryStream();

            var getObjectArgs = new GetObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName)
                .WithCallbackStream(async (stream) =>
                {
                    await stream.CopyToAsync(memoryStream, cancellationToken);
                    memoryStream.Position = 0;
                });

            await _minioClient.GetObjectAsync(getObjectArgs, cancellationToken);

            _logger.LogInformation(
                "Archivo descargado exitosamente. ObjectName: {ObjectName}, Size: {Size} bytes",
                objectName, memoryStream.Length);

            return memoryStream;
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex,
                "Error de MinIO al descargar archivo. ObjectName: {ObjectName}",
                objectName);
            throw new InvalidOperationException($"Error al descargar archivo de MinIO: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al descargar archivo. ObjectName: {ObjectName}",
                objectName);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task DeleteFileAsync(
        string objectName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(objectName))
                throw new ArgumentException("El nombre del objeto no puede estar vacío.", nameof(objectName));

            _logger.LogInformation(
                "Eliminando archivo de MinIO. Bucket: {Bucket}, ObjectName: {ObjectName}",
                _options.Bucket, objectName);

            var removeObjectArgs = new RemoveObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName);

            await _minioClient.RemoveObjectAsync(removeObjectArgs, cancellationToken);

            _logger.LogInformation(
                "Archivo eliminado exitosamente. ObjectName: {ObjectName}",
                objectName);
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex,
                "Error de MinIO al eliminar archivo. ObjectName: {ObjectName}",
                objectName);
            throw new InvalidOperationException($"Error al eliminar archivo de MinIO: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al eliminar archivo. ObjectName: {ObjectName}",
                objectName);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<bool> FileExistsAsync(
        string objectName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(objectName))
                return false;

            var statObjectArgs = new StatObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName);

            await _minioClient.StatObjectAsync(statObjectArgs, cancellationToken);
            return true;
        }
        catch (MinioException)
        {
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al verificar existencia del archivo. ObjectName: {ObjectName}",
                objectName);
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<List<string>> ListFilesAsync(
        string prefix = "",
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Listando archivos en MinIO. Bucket: {Bucket}, Prefix: {Prefix}",
                _options.Bucket, prefix);

            var files = new List<string>();

            var listObjectsArgs = new ListObjectsArgs()
                .WithBucket(_options.Bucket)
                .WithPrefix(prefix)
                .WithRecursive(true);

            var observable = _minioClient.ListObjectsAsync(listObjectsArgs, cancellationToken);

            // Suscribirse al observable para obtener los elementos
            var tcs = new TaskCompletionSource<bool>();
            
            observable.Subscribe(
                item => files.Add(item.Key),
                error =>
                {
                    _logger.LogError(error, "Error al listar archivos en MinIO");
                    tcs.SetException(error);
                },
                () => tcs.SetResult(true)
            );

            await tcs.Task;

            _logger.LogInformation(
                "Archivos listados exitosamente. Total: {Count}",
                files.Count);

            return files;
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex,
                "Error de MinIO al listar archivos. Prefix: {Prefix}",
                prefix);
            throw new InvalidOperationException($"Error al listar archivos de MinIO: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al listar archivos. Prefix: {Prefix}",
                prefix);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<string> GetPresignedUrlAsync(
        string objectName,
        int expiryInSeconds = 3600,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(objectName))
                throw new ArgumentException("El nombre del objeto no puede estar vacío.", nameof(objectName));

            if (expiryInSeconds <= 0 || expiryInSeconds > 604800) // Max 7 días
                throw new ArgumentException("El tiempo de expiración debe estar entre 1 segundo y 7 días.", nameof(expiryInSeconds));

            _logger.LogInformation(
                "Generando URL presignada. Bucket: {Bucket}, ObjectName: {ObjectName}, Expiry: {Expiry}s",
                _options.Bucket, objectName, expiryInSeconds);

            var presignedGetObjectArgs = new PresignedGetObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName)
                .WithExpiry(expiryInSeconds);

            var url = await _minioClient.PresignedGetObjectAsync(presignedGetObjectArgs);

            _logger.LogInformation(
                "URL presignada generada exitosamente. ObjectName: {ObjectName}",
                objectName);

            return url;
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex,
                "Error de MinIO al generar URL presignada. ObjectName: {ObjectName}",
                objectName);
            throw new InvalidOperationException($"Error al generar URL presignada: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error inesperado al generar URL presignada. ObjectName: {ObjectName}",
                objectName);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<FileMetadata> GetFileMetadataAsync(
        string objectName,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(objectName))
                throw new ArgumentException("El nombre del objeto no puede estar vacío.", nameof(objectName));

            _logger.LogInformation(
                "📋 Obteniendo metadatos del archivo. Bucket: {Bucket}, ObjectName: {ObjectName}",
                _options.Bucket, objectName);

            var statObjectArgs = new StatObjectArgs()
                .WithBucket(_options.Bucket)
                .WithObject(objectName);

            var stat = await _minioClient.StatObjectAsync(statObjectArgs, cancellationToken);

            var metadata = new FileMetadata
            {
                ObjectName = objectName,
                Size = stat.Size,
                ContentType = stat.ContentType ?? "application/octet-stream",
                LastModified = stat.LastModified,
                ETag = stat.ETag ?? string.Empty,
                VersionId = stat.VersionId,
                IsEncrypted = false // MinIO SDK actual no expone esta información en ObjectStat
            };

            // Agregar metadata personalizada si existe
            if (stat.MetaData != null)
            {
                foreach (var kvp in stat.MetaData)
                {
                    metadata.Metadata[kvp.Key] = kvp.Value;
                }
            }

            _logger.LogInformation(
                "✅ Metadatos obtenidos exitosamente. ObjectName: {ObjectName}, Size: {Size}, ContentType: {ContentType}",
                objectName, metadata.GetFormattedSize(), metadata.ContentType);

            return metadata;
        }
        catch (MinioException ex)
        {
            _logger.LogError(ex,
                "❌ Error de MinIO al obtener metadatos. ObjectName: {ObjectName}",
                objectName);
            throw new InvalidOperationException($"Error al obtener metadatos del archivo: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "❌ Error inesperado al obtener metadatos. ObjectName: {ObjectName}",
                objectName);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<(string objectName, long sizeInBytes)> CompressAndUploadImageAsync(
        string folderPath,
        string fileName,
        Stream imageStream,
        string contentType,
        int maxSizeKB = 500,
        int quality = 85,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(fileName));

            if (imageStream == null || imageStream.Length == 0)
                throw new ArgumentException("El stream de la imagen no puede estar vacío.", nameof(imageStream));

            // Validar que sea una imagen
            if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException($"El tipo de contenido debe ser una imagen. ContentType recibido: {contentType}", nameof(contentType));

            // Validar calidad
            if (quality < 1 || quality > 100)
                throw new ArgumentException("La calidad debe estar entre 1 y 100.", nameof(quality));

            _logger.LogInformation(
                "🗜️ Iniciando compresión de imagen: {FileName} (Tamaño original: {Size} bytes, Calidad: {Quality}%, Max: {MaxSize} KB)",
                fileName, imageStream.Length, quality, maxSizeKB);

            // Resetear posición del stream
            if (imageStream.CanSeek)
                imageStream.Position = 0;

            using var image = await Image.LoadAsync(imageStream, cancellationToken);
            
            _logger.LogInformation(
                "📐 Dimensiones originales: {Width}x{Height}",
                image.Width, image.Height);

            var compressedStream = new MemoryStream();
            long maxSizeBytes = maxSizeKB * 1024;
            int currentQuality = quality;
            int attempt = 0;
            const int maxAttempts = 5;

            // Comprimir iterativamente hasta alcanzar el tamaño deseado
            while (attempt < maxAttempts)
            {
                attempt++;
                compressedStream.SetLength(0);
                compressedStream.Position = 0;

                // Guardar según el formato
                if (contentType.Contains("png", StringComparison.OrdinalIgnoreCase))
                {
                    var encoder = new PngEncoder
                    {
                        CompressionLevel = PngCompressionLevel.BestCompression
                    };
                    await image.SaveAsync(compressedStream, encoder, cancellationToken);
                }
                else if (contentType.Contains("webp", StringComparison.OrdinalIgnoreCase))
                {
                    var encoder = new WebpEncoder
                    {
                        Quality = currentQuality
                    };
                    await image.SaveAsync(compressedStream, encoder, cancellationToken);
                }
                else // JPEG por defecto
                {
                    var encoder = new JpegEncoder
                    {
                        Quality = currentQuality
                    };
                    await image.SaveAsync(compressedStream, encoder, cancellationToken);
                }

                _logger.LogInformation(
                    "🔄 Intento {Attempt}/{MaxAttempts}: Tamaño comprimido: {Size} bytes (Calidad: {Quality}%)",
                    attempt, maxAttempts, compressedStream.Length, currentQuality);

                // Si alcanzamos el tamaño deseado o la calidad mínima, salir
                if (compressedStream.Length <= maxSizeBytes || currentQuality <= 30)
                    break;

                // Reducir calidad en 15% para el siguiente intento
                currentQuality = Math.Max(30, currentQuality - 15);
            }

            var finalSizeKB = compressedStream.Length / 1024.0;
            var compressionRatio = (1 - (double)compressedStream.Length / imageStream.Length) * 100;

            _logger.LogInformation(
                "✅ Compresión completada: {OriginalSize} KB → {FinalSize:F2} KB (Reducción: {Ratio:F1}%)",
                imageStream.Length / 1024, finalSizeKB, compressionRatio);

            // Subir imagen comprimida
            compressedStream.Position = 0;
            var objectName = await UploadFileAsync(
                folderPath,
                fileName,
                compressedStream,
                contentType,
                cancellationToken);

            return (objectName, compressedStream.Length);
        }
        catch (UnknownImageFormatException ex)
        {
            _logger.LogError(ex, "❌ Formato de imagen no reconocido: {FileName}", fileName);
            throw new InvalidOperationException("El archivo no es una imagen válida o el formato no es compatible.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al comprimir imagen: {FileName}", fileName);
            throw;
        }
    }

    /// <inheritdoc/>
    public async Task<string> GenerateThumbnailAsync(
        string folderPath,
        string fileName,
        Stream imageStream,
        int thumbnailWidth = 200,
        int thumbnailHeight = 200,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(fileName));

            if (imageStream == null || imageStream.Length == 0)
                throw new ArgumentException("El stream de la imagen no puede estar vacío.", nameof(imageStream));

            if (thumbnailWidth <= 0 || thumbnailWidth > 1000)
                throw new ArgumentException("El ancho del thumbnail debe estar entre 1 y 1000 píxeles.", nameof(thumbnailWidth));

            if (thumbnailHeight <= 0 || thumbnailHeight > 1000)
                throw new ArgumentException("El alto del thumbnail debe estar entre 1 y 1000 píxeles.", nameof(thumbnailHeight));

            _logger.LogInformation(
                "🖼️ Generando thumbnail: {FileName} ({Width}x{Height}px)",
                fileName, thumbnailWidth, thumbnailHeight);

            // Resetear posición del stream
            if (imageStream.CanSeek)
                imageStream.Position = 0;

            using var image = await Image.LoadAsync(imageStream, cancellationToken);

            _logger.LogInformation(
                "📐 Dimensiones originales: {Width}x{Height}",
                image.Width, image.Height);

            // Calcular el modo de resize (mantener proporción)
            var resizeOptions = new ResizeOptions
            {
                Size = new Size(thumbnailWidth, thumbnailHeight),
                Mode = ResizeMode.Max // Mantiene proporción sin recortar
            };

            image.Mutate(x => x.Resize(resizeOptions));

            _logger.LogInformation(
                "📐 Dimensiones del thumbnail: {Width}x{Height}",
                image.Width, image.Height);

            var thumbnailStream = new MemoryStream();

            // Guardar como JPEG con buena compresión
            var encoder = new JpegEncoder
            {
                Quality = 85
            };

            await image.SaveAsync(thumbnailStream, encoder, cancellationToken);

            var thumbnailSizeKB = thumbnailStream.Length / 1024.0;

            _logger.LogInformation(
                "✅ Thumbnail generado: {Size:F2} KB",
                thumbnailSizeKB);

            // Generar nombre para el thumbnail
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var thumbnailFileName = $"{fileNameWithoutExtension}_thumb_{thumbnailWidth}x{thumbnailHeight}{extension}";

            // Subir thumbnail
            thumbnailStream.Position = 0;
            var thumbnailPath = string.IsNullOrWhiteSpace(folderPath)
                ? $"thumbnails/{thumbnailFileName}"
                : $"{folderPath.TrimEnd('/')}/thumbnails/{thumbnailFileName}";

            var objectName = await UploadFileAsync(
                thumbnailPath,
                string.Empty, // El path ya incluye el nombre
                thumbnailStream,
                "image/jpeg",
                cancellationToken);

            _logger.LogInformation(
                "✅ Thumbnail subido exitosamente: {ObjectName}",
                objectName);

            return objectName;
        }
        catch (UnknownImageFormatException ex)
        {
            _logger.LogError(ex, "❌ Formato de imagen no reconocido: {FileName}", fileName);
            throw new InvalidOperationException("El archivo no es una imagen válida o el formato no es compatible.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error al generar thumbnail: {FileName}", fileName);
            throw;
        }
    }

    /// <summary>
    /// Asegura que el bucket configurado existe, si no lo crea.
    /// </summary>
    private async Task EnsureBucketExistsAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Listar buckets para verificar existencia
            var buckets = await _minioClient.ListBucketsAsync(cancellationToken);
            var found = buckets.Buckets.Any(b => b.Name == _options.Bucket);

            if (!found)
            {
                _logger.LogWarning(
                    "Bucket no existe, creando... Bucket: {Bucket}",
                    _options.Bucket);

                var mbArgs = new MakeBucketArgs()
                    .WithBucket(_options.Bucket);

                if (!string.IsNullOrWhiteSpace(_options.Region))
                {
                    mbArgs.WithLocation(_options.Region);
                }

                await _minioClient.MakeBucketAsync(mbArgs, cancellationToken);

                _logger.LogInformation(
                    "Bucket creado exitosamente. Bucket: {Bucket}",
                    _options.Bucket);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error al verificar/crear bucket. Bucket: {Bucket}",
                _options.Bucket);
            throw;
        }
    }

    /// <summary>
    /// Sanitiza el nombre del objeto eliminando o reemplazando caracteres peligrosos.
    /// </summary>
    private static string SanitizeObjectName(string objectName)
    {
        // Remover caracteres peligrosos (permitir letras, números, guiones, guiones bajos, puntos y barras)
        var invalidChars = new[] { '\\', '<', '>', '|', '"', '?', '*', ':' };
        
        foreach (var invalidChar in invalidChars)
        {
            objectName = objectName.Replace(invalidChar, '_');
        }

        // Remover espacios múltiples y reemplazar por guión bajo
        objectName = System.Text.RegularExpressions.Regex.Replace(objectName, @"\s+", "_");

        return objectName;
    }

    /// <summary>
    /// Valida la conexión a MinIO listando los buckets disponibles.
    /// </summary>
    private async Task<bool> ValidateConnection(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 Validando conexión a MinIO...");
            _logger.LogInformation("   Endpoint: {Endpoint}", _options.Endpoint);
            _logger.LogInformation("   UseSSL: {UseSSL}", _options.UseSSL);

            // Listar todos los buckets para validar la conexión
            var buckets = await _minioClient.ListBucketsAsync(cancellationToken);

            _logger.LogInformation("✅ Conexión a MinIO exitosa");
            _logger.LogInformation("📦 Buckets disponibles: {Count}", buckets.Buckets.Count);

            foreach (var bucket in buckets.Buckets)
            {
                _logger.LogInformation("   - {Name} (Creado: {Date})", bucket.Name, bucket.CreationDate);
            }

            // Verificar si el bucket configurado existe
            var targetBucketExists = buckets.Buckets.Any(b => b.Name == _options.Bucket);
            if (targetBucketExists)
            {
                _logger.LogInformation("✅ Bucket configurado '{Bucket}' encontrado", _options.Bucket);
            }
            else
            {
                _logger.LogWarning("⚠️ Bucket configurado '{Bucket}' NO encontrado", _options.Bucket);
                _logger.LogWarning("   Buckets disponibles: {Buckets}", 
                    string.Join(", ", buckets.Buckets.Select(b => b.Name)));
            }

            return true;
        }
        catch (ConnectionException connEx)
        {
            _logger.LogError(connEx, "❌ Error de conexión a MinIO");
            _logger.LogError("   Endpoint: {Endpoint}", _options.Endpoint);
            _logger.LogError("   UseSSL: {UseSSL}", _options.UseSSL);
            _logger.LogError("   Bucket configurado: {Bucket}", _options.Bucket);
            _logger.LogError("   InnerException: {Inner}", connEx.InnerException?.Message);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error inesperado conectando a MinIO: {Message}", ex.Message);
            _logger.LogError("   Tipo de excepción: {Type}", ex.GetType().FullName);
            _logger.LogError("   Endpoint: {Endpoint}", _options.Endpoint);
            _logger.LogError("   Bucket configurado: {Bucket}", _options.Bucket);
            _logger.LogError("   StackTrace: {Stack}", ex.StackTrace);
            return false;
        }
    }
}
