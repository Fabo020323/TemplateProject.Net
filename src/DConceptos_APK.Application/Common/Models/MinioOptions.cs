namespace DConceptos_APK.Application.Common.Models;

/// <summary>
/// Configuración para el servicio de almacenamiento MinIO.
/// </summary>
public class MinioOptions
{
    /// <summary>
    /// Clave de acceso para autenticación en MinIO.
    /// </summary>
    public string AccessKey { get; set; } = string.Empty;

    /// <summary>
    /// Clave secreta para autenticación en MinIO.
    /// </summary>
    public string SecretKey { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del bucket donde se almacenarán los archivos.
    /// </summary>
    public string Bucket { get; set; } = string.Empty;

    /// <summary>
    /// Endpoint del servidor MinIO (sin protocolo).
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// Puerto del servidor MinIO.
    /// </summary>
    public int Port { get; set; } = 9000;

    /// <summary>
    /// Indica si se debe usar SSL/TLS para la conexión.
    /// </summary>
    public bool UseSSL { get; set; } = false;

    /// <summary>
    /// Región del bucket (opcional).
    /// </summary>
    public string Region { get; set; } = string.Empty;
}
