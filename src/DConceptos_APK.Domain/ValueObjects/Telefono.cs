using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;

namespace DConceptos_APK.Domain.ValueObjects;

/// <summary>
/// Value Object que representa un número telefónico.
/// Soporta formato internacional con código de país.
/// </summary>
public sealed class Telefono : ValueObject
{
    public string Value { get; }

    private Telefono(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Crea un nuevo Telefono validando las reglas de negocio.
    /// </summary>
    /// <param name="value">Número telefónico en formato internacional (ej: +573001234567)</param>
    /// <exception cref="InvalidValueException">Se lanza cuando el valor no cumple las reglas de validación</exception>
    public static Telefono Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidValueException(
                "Telefono.Empty", 
                "El teléfono no puede estar vacío");
        }

        var trimmedValue = value.Trim();

        if (trimmedValue.Length < 7)
        {
            throw new InvalidValueException(
                "Telefono.TooShort", 
                "El teléfono debe tener al menos 7 caracteres");
        }

        if (trimmedValue.Length > 20)
        {
            throw new InvalidValueException(
                "Telefono.TooLong", 
                "El teléfono no puede exceder 20 caracteres");
        }

        // Validar formato internacional: opcional "+" al inicio, seguido de dígitos
        // Ejemplos válidos: +573001234567, 573001234567, 3001234567
        if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedValue, @"^\+?[1-9]\d{1,14}$"))
        {
            throw new InvalidValueException(
                "Telefono.InvalidFormat", 
                "El formato del teléfono no es válido. Use formato internacional (ej: +573001234567)");
        }

        return new Telefono(trimmedValue);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(Telefono telefono) => telefono.Value;
}
