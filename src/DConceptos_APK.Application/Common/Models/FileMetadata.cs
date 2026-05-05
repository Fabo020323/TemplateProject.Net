namespace DConceptos_APK.Application.Common.Models;

/// <summary>
/// Metadata de un archivo almacenado en MinIO.
/// </summary>
public class FileMetadata
{
    /// <summary>
    /// Nombre del objeto en MinIO (ruta completa).
    /// </summary>
    public string ObjectName { get; set; } = string.Empty;

    /// <summary>
    /// Tamaño del archivo en bytes.
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// Tipo de contenido MIME del archivo.
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de última modificación del archivo.
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// ETag del archivo (hash para verificar integridad).
    /// </summary>
    public string ETag { get; set; } = string.Empty;

    /// <summary>
    /// Metadatos adicionales personalizados.
    /// </summary>
    public Dictionary<string, string> Metadata { get; set; } = new();

    /// <summary>
    /// Versión del archivo (si está habilitado versionado en MinIO).
    /// </summary>
    public string? VersionId { get; set; }

    /// <summary>
    /// Indica si el archivo está encriptado en el servidor.
    /// </summary>
    public bool IsEncrypted { get; set; }

    /// <summary>
    /// Obtiene el tamaño del archivo en formato legible (KB, MB, GB).
    /// </summary>
    public string GetFormattedSize()
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = Size;
        int order = 0;
        
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }

    /// <summary>
    /// Determina si el archivo es una imagen basándose en el ContentType.
    /// </summary>
    public bool IsImage() =>
        ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determina si el archivo es un video basándose en el ContentType.
    /// </summary>
    public bool IsVideo() =>
        ContentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determina si el archivo es un documento basándose en el ContentType.
    /// </summary>
    public bool IsDocument() =>
        ContentType.Contains("pdf") ||
        ContentType.Contains("word") ||
        ContentType.Contains("document") ||
        ContentType.Contains("text");
}
