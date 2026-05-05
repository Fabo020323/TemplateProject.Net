namespace DConceptos_APK.Application.Common.Interfaces;

/// <summary>
/// Servicio de gestión de archivos con lógica de negocio.
/// Encapsula toda la lógica de subida, eliminación y obtención de URLs presignadas.
/// </summary>
public interface IFileManagementService
{
    /// <summary>
    /// Sube un archivo y elimina el anterior si existe.
    /// Retorna el objectName para guardar en la BD.
    /// </summary>
    /// <param name="fileStream">Stream del archivo a subir.</param>
    /// <param name="fileName">Nombre original del archivo.</param>
    /// <param name="contentType">Tipo MIME del archivo.</param>
    /// <param name="category">Categoría del archivo (avatar, project, chat, etc.).</param>
    /// <param name="entityId">ID de la entidad (userId, projectId, etc.).</param>
    /// <param name="previousObjectName">ObjectName del archivo anterior a eliminar (opcional).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>ObjectName del archivo subido para guardar en BD.</returns>
    Task<string> UploadAndReplaceAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        string category,
        Guid entityId,
        string? previousObjectName = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene una URL presignada para acceder a un archivo.
    /// </summary>
    /// <param name="objectName">ObjectName del archivo almacenado en BD.</param>
    /// <param name="expiryInDays">Días de validez de la URL (por defecto 7).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>URL presignada o null si el objectName es nulo/vacío.</returns>
    Task<string?> GetPresignedUrlAsync(
        string? objectName,
        int expiryInDays = 7,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina un archivo de forma segura (no falla si no existe).
    /// </summary>
    /// <param name="objectName">ObjectName del archivo a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task DeleteFileAsync(
        string objectName,
        CancellationToken cancellationToken = default);
}
