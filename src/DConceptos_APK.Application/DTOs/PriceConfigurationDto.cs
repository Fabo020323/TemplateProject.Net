namespace DConceptos_APK.Application.DTOs;

/// <summary>
/// DTO para representar una configuración de precio.
/// </summary>
public sealed record PriceConfigurationDto
{
    /// <summary>
    /// ID único de la configuración.
    /// </summary>
    public Guid Id { get; init; }
    
    /// <summary>
    /// Nombre de la configuración.
    /// </summary>
    public string Name { get; init; } = string.Empty;
    
    /// <summary>
    /// Precio configurado.
    /// </summary>
    public double Price { get; init; }
    
    /// <summary>
    /// Fecha de creación.
    /// </summary>
    public DateTime CreatedAt { get; init; }
    
    /// <summary>
    /// Fecha de última actualización.
    /// </summary>
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// DTO para actualizar una configuración de precio.
/// </summary>
public sealed record UpdatePriceConfigurationDto
{
    /// <summary>
    /// Nuevo precio.
    /// </summary>
    public double Price { get; init; }
}
