namespace DConceptos_APK.Application.Common.Errors;

using DConceptos_APK.Application.Common;

/// <summary>
/// Errores de dominio para la entidad Chat (Mensajes de Chat).
/// Centraliza todos los códigos de error en un solo lugar.
/// </summary>
public static class ChatErrors
{
    public static Error NotFound(Guid chatId) => 
        Error.NotFound(
            "CHAT_NOT_FOUND", 
            $"Mensaje de chat con ID {chatId} no encontrado");

    public static Error InvalidId() => 
        Error.Validation(
            "INVALID_CHAT_ID", 
            "El ID del mensaje no es válido");

    public static Error NotParticipant(Guid userId) => 
        Error.Forbidden(
            "CHAT_NOT_PARTICIPANT", 
            "No tienes permisos para acceder a este chat");

    public static Error ProjectNotFound(Guid projectId) => 
        Error.NotFound(
            "CHAT_PROJECT_NOT_FOUND", 
            $"No se encontró un chat asociado al proyecto {projectId}");

    public static Error EmptyMessage() => 
        Error.Validation(
            "CHAT_EMPTY_MESSAGE", 
            "El mensaje no puede estar vacío");

    public static Error DatabaseError() => 
        Error.Unexpected(
            "CHAT_DATABASE_ERROR", 
            "Error al acceder a la base de datos de mensajes");

    public static Error UnexpectedError() => 
        Error.Unexpected(
            "CHAT_UNEXPECTED_ERROR", 
            "Ocurrió un error inesperado al procesar la solicitud");
}
