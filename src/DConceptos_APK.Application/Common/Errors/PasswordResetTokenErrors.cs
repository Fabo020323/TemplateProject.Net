namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad PasswordResetToken (Token de Recuperación de Contraseña).
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class PasswordResetTokenErrors
{
    public static Error NotFound(string token) => 
        Error.NotFound(
            "PASSWORD_RESET_TOKEN_NOT_FOUND", 
            "Token de recuperación no encontrado o inválido");

    public static Error Expired() => 
        Error.BusinessRule(
            "PASSWORD_RESET_TOKEN_EXPIRED", 
            "El token de recuperación ha expirado. Solicite uno nuevo");

    public static Error AlreadyUsed() => 
        Error.BusinessRule(
            "PASSWORD_RESET_TOKEN_ALREADY_USED", 
            "Este token ya ha sido utilizado. Solicite uno nuevo");

    public static Error Invalid() => 
        Error.Validation(
            "PASSWORD_RESET_TOKEN_INVALID", 
            "El token de recuperación no es válido");

    public static Error UserNotFound() => 
        Error.NotFound(
            "PASSWORD_RESET_USER_NOT_FOUND", 
            "Usuario asociado al token no encontrado");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "PASSWORD_RESET_DATABASE_ERROR", 
            "Error al acceder a la base de datos de tokens");

    public static Error UnexpectedError() => 
        Error.Unexpected(
            "PASSWORD_RESET_UNEXPECTED_ERROR", 
            "Ocurrió un error inesperado al procesar la solicitud");
}
