using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;

namespace DConceptos_APK.Domain.ValueObjects;

/// <summary>
/// Value Object que representa el nombre completo de una persona.
/// </summary>
public sealed class NombreCompleto : ValueObject
{
    public string Value { get; }

    private NombreCompleto(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Crea un nuevo NombreCompleto validando las reglas de negocio.
    /// </summary>
    /// <exception cref="InvalidValueException">Se lanza cuando el valor no cumple las reglas de validación</exception>
    public static NombreCompleto Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueException(
                "NombreCompleto.Empty", 
                "El nombre completo es requerido");
        }

        var trimmedValue = value.Trim();

        if (trimmedValue.Length < 3)
        {
            throw new InvalidValueException(
                "NombreCompleto.TooShort", 
                "El nombre completo debe tener al menos 3 caracteres");
        }

        if (trimmedValue.Length > 200)
        {
            throw new InvalidValueException(
                "NombreCompleto.TooLong", 
                "El nombre completo no puede exceder 200 caracteres");
        }

        // Validar que solo contenga letras, espacios y caracteres válidos
        if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedValue, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
        {
            throw new InvalidValueException(
                "NombreCompleto.InvalidFormat", 
                "El nombre solo puede contener letras y espacios");
        }

        return new NombreCompleto(trimmedValue);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(NombreCompleto nombre) => nombre.Value;
}
