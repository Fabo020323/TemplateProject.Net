namespace DConceptos_APK.Application.Features.Users.Commands.DeleteUser;

using DConceptos_APK.Application.Common;
using MediatR;

/// <summary>
/// Command para eliminar permanentemente un usuario del sistema.
/// </summary>
/// <remarks>
/// Patrón CQRS - Command (Escritura, modifica datos).
/// 
/// IMPORTANTE: Esta operación realiza un "hard delete" (eliminación física).
/// El usuario SE ELIMINA PERMANENTEMENTE de la base de datos.
/// Esta acción NO es reversible.
/// 
/// AUTORIZACIÓN:
/// Solo usuarios con rol Admin o SuperAdmin pueden ejecutar este comando.
/// 
/// REGLAS DE NEGOCIO:
/// - No se puede eliminar un SuperAdmin
/// - El usuario debe existir en el sistema
/// - La eliminación es permanente e irreversible
/// 
/// IMPACTO:
/// - Se elimina el registro del usuario
/// - Proyectos asociados pueden quedar sin relación (dependiendo de configuración FK)
/// - Para desactivar temporalmente usar la funcionalidad de Activar/Desactivar
/// </remarks>
/// <param name="UserId">ID del usuario a eliminar</param>
public sealed record DeleteUserCommand(Guid UserId) : IRequest<Result<DeleteUserResponse>>;
