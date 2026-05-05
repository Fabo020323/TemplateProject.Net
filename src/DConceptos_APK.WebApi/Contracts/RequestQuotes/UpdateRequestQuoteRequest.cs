namespace DConceptos_APK.WebApi.Contracts.RequestQuotes;

using DConceptos_APK.Domain.Enums;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Request para actualizar una solicitud de cotización existente.
/// </summary>
/// <remarks>
/// <para><strong>IMPORTANTE - UPDATE PARCIAL:</strong></para>
/// <para>Esta es una operación de UPDATE PARCIAL. Solo se actualizan los campos que se envían con un valor.</para>
/// 
/// <para><strong>Campos requeridos:</strong></para>
/// <list type="bullet">
/// <item><description><c>Id</c>: Identificador único de la solicitud a actualizar (obligatorio)</description></item>
/// </list>
/// 
/// <para><strong>Campos opcionales (nullables):</strong></para>
/// <list type="bullet">
/// <item><description><c>Topic</c>, <c>Space</c>, <c>Local</c>, <c>Place</c>, <c>Ubication</c>, <c>ArchitecturalStyle</c>: 
/// Enums que definen características del proyecto. Si se envían como <c>null</c>, no se actualizan.</description></item>
/// <item><description><c>Price</c>: Precio de la cotización. Si es <c>null</c>, no se actualiza.</description></item>
/// <item><description><c>InspectedByTechnician</c>: Indica si fue inspeccionado por el técnico. Si es <c>null</c>, no se actualiza.</description></item>
/// <item><description><c>TechnicianId</c>: ID del técnico a asignar. Si es <c>null</c>, no se actualiza la asignación.</description></item>
/// </list>
/// 
/// <para><strong>Listas de enums:</strong></para>
/// <list type="bullet">
/// <item><description><c>Specialities</c>: Lista de especialidades requeridas. 
/// Si es <c>null</c> o vacía, no se actualiza. Si contiene valores, reemplaza la lista completa.</description></item>
/// <item><description><c>Phases</c>: Lista de fases del proyecto. 
/// Si es <c>null</c> o vacía, no se actualiza. Si contiene valores, reemplaza la lista completa.</description></item>
/// </list>
/// 
/// <para><strong>Otros campos:</strong></para>
/// <list type="bullet">
/// <item><description><c>ReferenceImage</c>: URL de imagen de referencia (máximo 500 caracteres). 
/// Si es <c>null</c> o vacío, no se actualiza.</description></item>
/// </list>
/// 
/// <para><strong>Ejemplo de uso - Actualizar solo el precio:</strong></para>
/// <code>
/// {
///   "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
///   "price": 1500.00
/// }
/// </code>
/// 
/// <para><strong>Ejemplo de uso - Actualizar múltiples campos:</strong></para>
/// <code>
/// {
///   "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
///   "topic": 1,
///   "space": 2,
///   "price": 2000.00,
///   "specialities": [1, 2, 3],
///   "phases": [1, 2]
/// }
/// </code>
/// </remarks>
public sealed record UpdateRequestQuoteRequest
{
    /// <summary>
    /// Identificador único de la solicitud de cotización a actualizar.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    [Required(ErrorMessage = "El ID de la solicitud es obligatorio")]
    public Guid Id { get; init; }

    /// <summary>
    /// Tema o tipo de proyecto (OutdoorAreas=1, Housing=2, Gastronomy=3, Educational=4).
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>2</example>
    public Topic? Topic { get; init; }

    /// <summary>
    /// Precio de la cotización en la moneda local.
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>1500.00</example>
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public double? Price { get; init; }

    /// <summary>
    /// Ubicación geográfica del proyecto (CentroHabana=1, HabanaEste=2, OesteHabana=3).
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>1</example>
    public Places? Place { get; init; }

    /// <summary>
    /// Rango de cantidad de locales según el tipo de proyecto.
    /// Debe corresponder al Topic seleccionado. Ver enum Locals.
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>11</example>
    public Locals? Local { get; init; }

    /// <summary>
    /// Rango de espacio/área según el tipo de proyecto.
    /// Debe corresponder al Topic seleccionado. Ver enum Space.
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>12</example>
    public Space? Space { get; init; }

    /// <summary>
    /// Ubicación específica del proyecto (CentroHabana=1, HabanaEste=2, OesteHabana=3).
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>1</example>
    public Ubication? Ubication { get; init; }

    /// <summary>
    /// Estilo arquitectónico deseado (Colonial=1, Modern=2, Contemporany=3).
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>2</example>
    public ArchitecturalStyle? ArchitecturalStyle { get; init; }

    /// <summary>
    /// Lista de especialidades a contratar.
    /// Si es null o vacía, no se actualiza. Si contiene valores, reemplaza la lista completa.
    /// Valores: InteriorDesign=1, Architecture=2, CivilEngineering=3, Hydraulic_SanitaryEngineering=4, ElectricalEngineering=5, Other=6
    /// </summary>
    /// <example>[1, 2, 3]</example>
    public IEnumerable<SpecialityToBeHired>? Specialities { get; init; }

    /// <summary>
    /// Lista de fases del proyecto.
    /// Si es null o vacía, no se actualiza. Si contiene valores, reemplaza la lista completa.
    /// Valores: Survey=1, ConceptualIdea=2, ExecuteTechnicalProject=3, ConstructionBudget=4, TechnicalAssistance=5
    /// </summary>
    /// <example>[1, 2, 3]</example>
    public IEnumerable<ProjectPhase>? Phases { get; init; }

    /// <summary>
    /// URL de la imagen de referencia del proyecto (máximo 500 caracteres).
    /// Opcional - Si es null o vacío, no se actualiza.
    /// </summary>
    /// <example>https://ejemplo.com/imagen.jpg</example>
    [MaxLength(500, ErrorMessage = "La URL de la imagen no puede exceder los 500 caracteres")]
    public string? ReferenceImage { get; init; }

    /// <summary>
    /// ID del técnico profesional a asignar a esta solicitud.
    /// Opcional - Si es null, no se actualiza la asignación de técnico.
    /// El usuario debe tener rol de ProfesionalTecnico.
    /// </summary>
    /// <example>3fa85f64-5717-4562-b3fc-2c963f66afa6</example>
    public Guid? TechnicianId { get; init; }

    /// <summary>
    /// Indica si el proyecto fue inspeccionado físicamente por el técnico.
    /// Opcional - Si es null, no se actualiza.
    /// </summary>
    /// <example>true</example>
    public bool? InspectedByTechnician { get; init; }
}