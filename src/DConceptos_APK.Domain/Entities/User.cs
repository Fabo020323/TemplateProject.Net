namespace DConceptos_APK.Domain.Entities;

using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Events.User;
using DConceptos_APK.Domain.Exceptions;

/// <summary>
/// Entidad que representa un usuario del sistema DConceptos.
/// </summary>
/// <remarks>
/// User puede tener uno de cuatro roles:
/// - SuperAdmin: Administración total del sistema
/// - Administrador: Gestión de usuarios y configuraciones
/// - ProfesionalTecnico: Arquitecto/Ingeniero que ejecuta proyectos
/// - Cliente: Solicita servicios y aprueba entregables
///
/// Reglas de negocio:
/// - Email debe ser único en el sistema
/// - Un usuario puede cambiar de rol (excepto SuperAdmin)
/// - Solo usuarios activos pueden autenticarse
/// </remarks>
public sealed class User : BaseEntity
{
    public NombreCompleto NombreCompleto { get; private set; } = null!;

 
    public Email Email { get; private set; } = null!;

   
    public string PasswordHash { get; private set; } = string.Empty;

    
    public RolUser Rol { get; private set; }

    
    public bool IsActive { get; private set; }

    
    public Telefono? Telefono { get; private set; }

    
    public string? AvatarUrl { get; private set; }

    public DateTime? LastAccess { get; private set; }

    // Propiedad legacy para compatibilidad - será removida
    [Obsolete("Use IsActive en su lugar")]
    public bool Activo => IsActive;

   
    private User()
    {
        // Requerido por EF Core
        IsActive = true;
    }

    /// <summary>
    /// Constructor privado para uso interno.
    /// </summary>
    private User(
        NombreCompleto nombreCompleto,
        Email email,
        string passwordHash,
        RolUser rol)
    {
        NombreCompleto = nombreCompleto;
        Email = email;
        PasswordHash = passwordHash;
        Rol = rol;
        IsActive = true; // Por defecto activo
    }

    /// <summary>
    /// Factory method para crear un nuevo usuario.
    /// </summary>
    public static User Create(
        NombreCompleto nombreCompleto,
        Email email,
        string passwordHash,
        RolUser rol, 
        string? avatarUrl = null,
        Telefono? telefono = null)
    {
        // Validar password hash
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new InvalidValueException("USER_PASSWORD_HASH_EMPTY",
                "El hash de contraseña es requerido");

        var usuario = new User(nombreCompleto, email, passwordHash, rol);
        
        if (avatarUrl != null)
            usuario.UpdateAvatar(avatarUrl);
        
        if (telefono != null)
            usuario.UpdateTelefono(telefono);

        // Publicar evento de dominio
        usuario.AddDomainEvent(new UserCreatedEvent(
            usuario.Id,
            usuario.Email.Value,
            usuario.Rol));

        return usuario;
    }

    /// <summary>
    /// Actualiza el nombre completo del usuario.
    /// </summary>
    public void UpdateNombreCompleto(NombreCompleto nuevoNombre)
    {
        NombreCompleto = nuevoNombre;
    }

    /// <summary>
    /// Actualiza el teléfono del usuario.
    /// </summary>
    public void UpdateTelefono(Telefono? telefono)
    {
        Telefono = telefono;
    }

    /// <summary>
    /// Actualiza el avatar del usuario.
    /// </summary>
    public void UpdateAvatar(string? avatarUrl)
    {
        if (!string.IsNullOrWhiteSpace(avatarUrl) && avatarUrl.Length > 500)
            throw new InvalidValueException("USER_AVATAR_URL_TOO_LONG",
                "La URL del avatar no puede tener más de 500 caracteres");

        AvatarUrl = avatarUrl?.Trim();
    }

    /// <summary>
    /// Cambia el rol del usuario.
    /// </summary>
    /// <remarks>
    /// Regla de negocio: No se puede cambiar el rol de SuperAdmin
    /// </remarks>
    public void CambiarRol(RolUser nuevoRol, RolUser rolActuante)
    {
        // Regla: Solo SuperAdmin puede cambiar roles
        if (rolActuante != RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "User_DONT_NO_HAVE_PERMISSIONS_TO_CHANGE_ROL",
                "Solo un SuperAdmin puede cambiar roles");

        // Regla: No se puede modificar el rol de SuperAdmin
        if (Rol == RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "USER_CANNOT_CHANGE_SUPERADMIN",
                "No se puede modificar el rol de un SuperAdmin");

        // Regla: No se puede asignar rol SuperAdmin a otros usuarios
        if (nuevoRol == RolUser.SuperAdmin)
            throw new BusinessRuleViolationException(
                "USER_CANNOT_ASSIGN_SUPERADMIN",
                "No se pueden crear nuevos SuperAdmin");

        Rol = nuevoRol;

        AddDomainEvent(new UserRolChangedEvent(Id, Rol, nuevoRol));
    }

    /// <summary>
    /// Desactiva el usuario (no podrá autenticarse).
    /// </summary>
    public void Desactivar()
    {
        if (!IsActive)
            throw new InvalidValueException("USER_ALREADY_INACTIVE",
                "El usuario ya está inactivo");

        IsActive = false;

        AddDomainEvent(new UserDesactivatedRol(Id, Email.Value));
    }

    /// <summary>
    /// Reactiva el usuario.
    /// </summary>
    public void Activar()
    {
        if (IsActive)
            throw new InvalidValueException("USER_ALREADY_ACTIVE",
                "El usuario ya está activo");

        IsActive = true;

        AddDomainEvent(new UserActivatedEvent(Id, Email.Value));
    }

    /// <summary>
    /// Actualiza el hash de contraseña.
    /// </summary>
    public void ActualizarPassword(string nuevoPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(nuevoPasswordHash))
            throw new InvalidValueException("USER_PASSWORD_HASH_EMPTY",
                "El hash de contraseña es requerido");

        PasswordHash = nuevoPasswordHash;

        AddDomainEvent(new UserChangePasswordEvent(Id));
    }

    /// <summary>
    /// Actualizar el ultimo acceso
    /// </summary>
    public void RecordLastLogin(DateTime dateTime)
    {
        LastAccess = dateTime;
    }

    /// <summary>
    /// Verifica si el usuario tiene un rol específico.
    /// </summary>
    public bool TieneRol(RolUser rol) => Rol == rol;

    /// <summary>
    /// Verifica si el usuario es un profesional técnico.
    /// </summary>
    public bool EsProfesionalTecnico() => Rol == RolUser.ProfesionalTecnico;

    /// <summary>
    /// Verifica si el usuario es un cliente.
    /// </summary>
    public bool EsCliente() => Rol == RolUser.Cliente;

    /// <summary>
    /// Verifica si el usuario es administrador o superior.
    /// </summary>
    public bool EsAdministrador() =>
        Rol == RolUser.SuperAdmin || Rol == RolUser.Admin;
}
