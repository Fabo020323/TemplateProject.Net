namespace DConceptos_APK.WebApi.Contracts.Projects;
using System.ComponentModel.DataAnnotations;

public sealed record ArchiveOrDesarchiveProjectRequest
{
    /// <summary>
    /// Indica si el proyecto debe ser archivado o desarchivado.
    /// </summary>
    /// <example>true</example>
    [Required(ErrorMessage = "El estado de archivo es requerido")]
    public bool IsArchived { get; init; }
    [StringLength(500, MinimumLength = 10, ErrorMessage = "La razón debe tener entre 10 y 500 caracteres.")]
    public string? Reason { get; init; }
}