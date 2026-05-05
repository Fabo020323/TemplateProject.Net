namespace DConceptos_APK.WebApi.Contracts.RequestQuotes;

using DConceptos_APK.Domain.Enums;

/// <summary>
/// Request para crear una nueva solicitud de cotización.
/// </summary>
public sealed record CreateRequestQuoteRequest
{
    /// <summary>
    /// Tema del proyecto (OutdoorAreas, Housing, Gastronomy, Educational).
    /// </summary>
    public Topic Topic { get; init; }

    /// <summary>
    /// Tipo de lugar (DetachedHouse, Apartment, Studio).
    /// </summary>
    public Places Place { get; init; }

    /// <summary>
    /// Cantidad de locales según el tema.
    /// </summary>
    public Locals Local { get; init; }

    /// <summary>
    /// Rango de espacio en metros cuadrados según el tema.
    /// </summary>
    public Space Space { get; init; }

    /// <summary>
    /// Ubicación del proyecto.
    /// </summary>
    public Ubication Ubication { get; init; }

    /// <summary>
    /// Estilo arquitectónico deseado.
    /// </summary>
    public ArchitecturalStyle ArchitecturalStyle { get; init; }

    /// <summary>
    /// Lista de especialidades a contratar.
    /// </summary>
    public List<SpecialityToBeHired> SpecialityToBeHireds { get; init; } = new();

    /// <summary>
    /// Lista de fases del proyecto a cubrir.
    /// </summary>
    public List<ProjectPhase> ProjectPhases { get; init; } = new();

    /// <summary>
    /// URL de imagen de referencia (opcional).
    /// </summary>
    public string? ReferenceImage { get; init; }
}
