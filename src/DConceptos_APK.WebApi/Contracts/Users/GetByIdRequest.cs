namespace DConceptos_APK.WebApi.Contracts.Users;

/// <summary>
/// Request DTO para obtener un usuario por su ID.
/// Mantiene consistencia con el patrón Request → Query del resto de endpoints.
/// </summary>
public record GetByIdRequest(Guid Id);
