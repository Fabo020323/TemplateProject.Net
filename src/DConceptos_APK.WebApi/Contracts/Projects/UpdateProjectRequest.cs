namespace DConceptos_APK.WebApi.Contracts.Projects;
using System.ComponentModel.DataAnnotations;
public sealed record UpdateProjectRequest
{
    [Required(ErrorMessage = "El ID del proyecto es requerido")]
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? CompleteUbication { get; init; }
    public double? AreaMetersSquared { get; init; }
    public DateTime? EstimatedEndDate { get; init; }
    public DateTime? ActualEndDate { get; init; }
}