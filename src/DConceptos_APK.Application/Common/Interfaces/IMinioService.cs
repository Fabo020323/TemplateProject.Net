namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio para gestionar el almacenamiento de archivos en MinIO.
/// Soporta operaciones de subida, descarga, eliminación y listado de archivos.
/// </summary>
public interface IMinioService
{
    /// <summary>
    /// Sube un archivo al bucket de MinIO.
    /// </summary>
    /// <param name="fileName">Nombre del archivo a guardar.</param>
    /// <param name="fileStream">Stream del archivo.</param>
    /// <param name="contentType">Tipo MIME del archivo (ej: image/jpeg, video/mp4).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>URL del archivo subido.</returns>
    Task<string> UploadFileAsync(
        string fileName, 
        Stream fileStream, 
        string contentType, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sube un archivo al bucket de MinIO con una ruta específica.
    /// </summary>
    /// <param name="folderPath">Ruta de la carpeta dentro del bucket (ej: "chat/images").</param>
    /// <param name="fileName">Nombre del archivo a guardar.</param>
    /// <param name="fileStream">Stream del archivo.</param>
    /// <param name="contentType">Tipo MIME del archivo.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>URL del archivo subido.</returns>
    Task<string> UploadFileAsync(
        string folderPath,
        string fileName, 
        Stream fileStream, 
        string contentType, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Descarga un archivo del bucket de MinIO.
    /// </summary>
    /// <param name="objectName">Nombre del objeto en MinIO (ruta completa).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Stream del archivo descargado.</returns>
    Task<Stream> DownloadFileAsync(
        string objectName, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un archivo del bucket de MinIO.
    /// </summary>
    /// <param name="objectName">Nombre del objeto a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task DeleteFileAsync(
        string objectName, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si un archivo existe en el bucket.
    /// </summary>
    /// <param name="objectName">Nombre del objeto a verificar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>True si el archivo existe, false en caso contrario.</returns>
    Task<bool> FileExistsAsync(
        string objectName, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista todos los archivos en una ruta específica del bucket.
    /// </summary>
    /// <param name="prefix">Prefijo de la ruta (ej: "chat/images/").</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Lista de nombres de archivos.</returns>
    Task<List<string>> ListFilesAsync(
        string prefix = "", 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una URL temporal (presigned) para acceder al archivo.
    /// </summary>
    /// <param name="objectName">Nombre del objeto.</param>
    /// <param name="expiryInSeconds">Tiempo de expiración en segundos (por defecto 3600 = 1 hora).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>URL temporal para acceder al archivo.</returns>
    Task<string> GetPresignedUrlAsync(
        string objectName, 
        int expiryInSeconds = 3600, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene los metadatos de un archivo almacenado en MinIO.
    /// </summary>
    /// <param name="objectName">Nombre del objeto.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Metadatos del archivo incluyendo tamaño, tipo MIME, fecha de modificación, etc.</returns>
    Task<DConceptos_APK.Application.Common.Models.FileMetadata> GetFileMetadataAsync(
        string objectName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Comprime una imagen antes de subirla a MinIO.
    /// Reduce el tamaño del archivo manteniendo calidad aceptable.
    /// </summary>
    /// <param name="folderPath">Ruta de la carpeta dentro del bucket.</param>
    /// <param name="fileName">Nombre del archivo a guardar.</param>
    /// <param name="imageStream">Stream de la imagen original.</param>
    /// <param name="contentType">Tipo MIME de la imagen.</param>
    /// <param name="maxSizeKB">Tamaño máximo deseado en KB (por defecto 500 KB).</param>
    /// <param name="quality">Calidad de compresión (1-100, por defecto 85).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Nombre del objeto subido y tamaño final en bytes.</returns>
    Task<(string objectName, long sizeInBytes)> CompressAndUploadImageAsync(
        string folderPath,
        string fileName,
        Stream imageStream,
        string contentType,
        int maxSizeKB = 500,
        int quality = 85,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Genera un thumbnail (miniatura) de una imagen y lo sube a MinIO.
    /// </summary>
    /// <param name="folderPath">Ruta de la carpeta dentro del bucket.</param>
    /// <param name="fileName">Nombre del archivo original.</param>
    /// <param name="imageStream">Stream de la imagen original.</param>
    /// <param name="thumbnailWidth">Ancho del thumbnail (por defecto 200px).</param>
    /// <param name="thumbnailHeight">Alto del thumbnail (por defecto 200px).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Nombre del objeto del thumbnail subido.</returns>
    Task<string> GenerateThumbnailAsync(
        string folderPath,
        string fileName,
        Stream imageStream,
        int thumbnailWidth = 200,
        int thumbnailHeight = 200,
        CancellationToken cancellationToken = default);
}
