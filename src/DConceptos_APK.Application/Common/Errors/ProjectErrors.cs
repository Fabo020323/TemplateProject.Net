namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad Project (Proyecto).
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class ProjectErrors
{
    public static Error NotFound(Guid projectId) => 
        Error.NotFound(
            "PROJECT_NOT_FOUND", 
            $"Proyecto con ID {projectId} no encontrado");

    public static Error InvalidId() => 
        Error.Validation(
            "INVALID_PROJECT_ID", 
            "El ID del proyecto no es válido");

    public static Error InvalidStatus() => 
        Error.BusinessRule(
            "INVALID_PROJECT_STATUS", 
            "El estado del proyecto no permite esta operación");

    public static Error NotOwner(Guid userId) => 
        Error.Forbidden(
            "PROJECT_NOT_OWNER", 
            "No tienes permisos para acceder a este proyecto");

    public static Error AlreadyCompleted() => 
        Error.BusinessRule(
            "PROJECT_ALREADY_COMPLETED", 
            "El proyecto ya ha sido completado y no puede ser modificado");

    public static Error InvalidPhase() => 
        Error.BusinessRule(
            "INVALID_PROJECT_PHASE", 
            "La fase del proyecto no es válida para esta operación");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "PROJECT_DATABASE_ERROR", 
            "Error al acceder a la base de datos de proyectos");

    public static Error UnexpectedError(Exception ex) => 
        Error.Unexpected(
            "PROJECT_UNEXPECTED_ERROR", 
            $"Ocurrió un error inesperado al procesar la solicitud: {ex.Message}");
    public static Error ValidationError(string message) => 
        Error.Validation(
            "PROJECT_VALIDATION_ERROR", 
            message);
    public static Error BusinessRuleViolation(string code, string message) => 
        Error.BusinessRule(
            code, 
            message);
    public static Error PhasesNotFound(Guid projectId) => 
        Error.NotFound(
            "PROJECT_PHASES_NOT_FOUND", 
            $"No se encontraron fases para el proyecto con ID {projectId}");
}
