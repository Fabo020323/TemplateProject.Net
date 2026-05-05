namespace DConceptos_APK.Domain.Enums;

/// <summary>
/// Roles de usuario en la plataforma DConceptos.
/// </summary>
/// <remarks>
/// Jerarquía de permisos (de mayor a menor):
/// SuperAdmin > Administrador > ProfesionalTecnico > Cliente
///
/// - SuperAdmin: Administrador del sistema completo
/// - Administrador: Gestiona usuarios y configuraciones
/// - ProfesionalTecnico: Arquitectos/Ingenieros que ejecutan proyectos
/// - Cliente: Solicita servicios y aprueba entregables
/// </remarks>
public enum RolUser
{
    /// <summary>
    /// Superadministrador del sistema (acceso total).
    /// </summary>
    SuperAdmin = 1,

    /// <summary>
    /// Administrador de la plataforma.
    /// </summary>
    Admin = 2,

    /// <summary>
    /// Profesional técnico (arquitecto, ingeniero).
    /// Ejecuta proyectos y obras.
    /// </summary>
    ProfesionalTecnico = 3,

    /// <summary>
    /// Cliente que solicita servicios.
    /// </summary>
    Cliente = 4
}
