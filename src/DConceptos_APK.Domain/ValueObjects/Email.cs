namespace DConceptos_APK.Domain.ValueObjects;

using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;
using System.Text.RegularExpressions;

/// <summary>
/// Value Object que representa una dirección de correo electrónico válida.
/// </summary>
/// <remarks>
/// ¿Para qué sirve Email?
/// - Validación: Solo emails válidos pueden crearse
/// - Tipado fuerte: string es genérico, Email es específico
/// - Normalización: Convierte a minúsculas automáticamente
/// - Semántica: El dominio habla de "Email", no de "string"
///
/// En DConceptos, Email se usa en:
/// - User (email de autenticación)
/// - Notificaciones por correo
/// - Invitaciones a proyectos
/// </remarks>
public sealed class Email : ValueObject
{
    // Patrón regex estándar para validar emails
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Valor del email normalizado (minúsculas).
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Constructor privado. Usar Email.Create() para instanciar.
    /// </summary>
    private Email(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Crea un Email validando y normalizando el valor.
    /// </summary>
    /// <param name="email">Dirección de email a validar</param>
    /// <returns>Result con Email si es válido, o Error si no</returns>
    public static Email Create(string email)
    {
        // Validar que no esté vacío
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidValueException("EMAIL_EMPTY", "El email no puede estar vacío");

        // Normalizar: convertir a minúsculas y quitar espacios
        var normalizado = email.Trim().ToLowerInvariant();

        // Validar longitud máxima (RFC 5321 especifica 254 caracteres)
        if (normalizado.Length > 254)
            throw new InvalidValueException("EMAIL_TOO_LONG", "El email no puede tener más de 254 caracteres");
        // Validar formato con regex
        if (!EmailRegex.IsMatch(normalizado))
            throw new InvalidValueException("EMAIL_INVALID_FORMAT", "El formato del email es inválido");
        return new Email(normalizado);
    }

    /// <summary>
    /// Extrae el dominio del email (parte después de @).
    /// </summary>
    public string GetDomain()
    {
        var atIndex = Value.IndexOf('@');
        return atIndex >= 0 ? Value.Substring(atIndex + 1) : string.Empty;
    }

    /// <summary>
    /// Extrae la parte local del email (antes de @).
    /// </summary>
    public string GetLocalPart()
    {
        var atIndex = Value.IndexOf('@');
        return atIndex >= 0 ? Value.Substring(0, atIndex) : Value;
    }

    /// <summary>
    /// Verifica si el email pertenece a un dominio específico.
    /// </summary>
    public bool IsFromDomain(string domain)
    {
        return GetDomain().Equals(domain, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Componentes para igualdad del Value Object.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <summary>
    /// Representación en cadena del email.
    /// </summary>
    public override string ToString() => Value;

    /// <summary>
    /// Conversión implícita a string.
    /// </summary>
    public static implicit operator string(Email email) => email.Value;
}
