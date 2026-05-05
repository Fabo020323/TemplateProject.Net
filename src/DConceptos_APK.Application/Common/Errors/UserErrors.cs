namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad User.
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class UserErrors
{
    public static Error NotFound(Guid userId) => 
        Error.NotFound(
            "USER_NOT_FOUND", 
            $"Usuario con ID {userId} no encontrado");

    public static Error InvalidId() => 
        Error.Validation(
            "INVALID_USER_ID", 
            "El ID del usuario no es válido");

    public static Error EmailAlreadyExists(string email) => 
        Error.Conflict(
            "USER_EMAIL_EXISTS", 
            $"Ya existe un usuario con el email {email}");

    public static Error InvalidPassword() => 
        Error.Validation(
            "INVALID_PASSWORD", 
            "La contraseña no cumple con los requisitos de seguridad");

    public static Error EmailNotFound(string email) => 
        Error.NotFound(
            "USER_EMAIL_NOT_FOUND", 
            $"No existe un usuario con el email {email}");

    public static Error InvalidCredentials() => 
        Error.Unauthorized(
            "INVALID_CREDENTIALS", 
            "Email o contraseña incorrectos");

    public static Error InactiveUser() => 
        Error.Forbidden(
            "USER_INACTIVE", 
            "El usuario está inactivo. Contacte al administrador");

    public static Error CurrentPasswordIncorrect() => 
        Error.Validation(
            "CURRENT_PASSWORD_INCORRECT", 
            "La contraseña actual es incorrecta");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "USER_DATABASE_ERROR", 
            "Error al acceder a la base de datos de usuarios");

    public static Error UnexpectedError() => 
        Error.Unexpected(
            "USER_UNEXPECTED_ERROR", 
            "Ocurrió un error inesperado al procesar la solicitud");
}
