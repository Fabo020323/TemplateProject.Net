using DConceptos_APK.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Infrastructure.Services;

/// <summary>
/// Servicio de gestión de archivos con lógica de infraestructura.
/// Encapsula toda la complejidad de subida, eliminación y obtención de URLs.
/// </summary>
public class FileManagementService : IFileManagementService
{
    private readonly IMinioService _minioService;
    private readonly ILogger<FileManagementService> _logger;

    public FileManagementService(
        IMinioService minioService,
        ILogger<FileManagementService> logger)
    {
        _minioService = minioService;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<string> UploadAndReplaceAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        string category,
        Guid entityId,
        string? previousObjectName = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Subiendo archivo. Categoría: {Category}, EntityId: {EntityId}, Archivo: {FileName}, Tamaño: {Size} bytes",
                category, entityId, fileName, fileStream.Length);

            // Generar nombre único: categoria_entityId_timestamp.ext
            var extension = Path.GetExtension(fileName);
            var uniqueFileName = $"{category}_{entityId}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";

            // Subir a MinIO
            var objectName = await _minioService.UploadFileAsync(
                fileName: uniqueFileName,
                fileStream: fileStream,
                contentType: contentType,
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Archivo subido exitosamente. ObjectName: {ObjectName}",
                objectName);

            // Eliminar archivo anterior si existe
            if (!string.IsNullOrWhiteSpace(previousObjectName))
            {
                await DeleteFileAsync(previousObjectName, cancellationToken);
            }

            return objectName;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error al subir archivo. Categoría: {Category}, EntityId: {EntityId}",
                category, entityId);
            throw new InvalidOperationException(
                $"Error al subir el archivo. Por favor, intente nuevamente.", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<string?> GetPresignedUrlAsync(
        string? objectName,
        int expiryInDays = 7,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(objectName))
            return null;

        try
        {
            var expiryInSeconds = expiryInDays * 24 * 60 * 60;
            var presignedUrl = await _minioService.GetPresignedUrlAsync(
                objectName,
                expiryInSeconds,
                cancellationToken);

            _logger.LogDebug(
                "URL presignada generada para: {ObjectName}, Expiración: {Days} días",
                objectName, expiryInDays);

            return presignedUrl;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "No se pudo generar URL presignada para: {ObjectName}",
                objectName);
            // No lanzar excepción, retornar null para no bloquear el flujo
            return null;
        }
    }

    /// <inheritdoc/>
    public async Task DeleteFileAsync(
        string objectName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(objectName))
            return;

        try
        {
            await _minioService.DeleteFileAsync(objectName, cancellationToken);
            _logger.LogInformation("Archivo eliminado: {ObjectName}", objectName);
        }
        catch (Exception ex)
        {
            // No fallar si no se puede eliminar (archivo puede no existir)
            _logger.LogWarning(ex,
                "No se pudo eliminar archivo: {ObjectName}. Continuando...",
                objectName);
        }
    }
}
