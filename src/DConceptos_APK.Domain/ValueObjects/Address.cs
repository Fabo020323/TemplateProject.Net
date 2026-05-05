namespace DConceptos_APK.Domain.ValueObjects;


using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Exceptions;


public sealed class Address : ValueObject
{
    /// <summary>
    /// Provincia del Ecuador (ej: "Pichincha", "Guayas").
    /// </summary>
    public string Provincia { get; }

    /// <summary>
    /// Ciudad o cantón (ej: "Quito", "Guayaquil").
    /// </summary>
    public string Ciudad { get; }

    /// <summary>
    /// Dirección completa (calle, número, referencia).
    /// </summary>
    public string DireccionCompleta { get; }

    /// <summary>
    /// Coordenadas opcionales (formato: "lat,lng").
    /// </summary>
    public string? Coordenadas { get; }

    /// <summary>
    /// Constructor privado. Usar Address.Create() para instanciar.
    /// </summary>
    private Address(
        string provincia,
        string ciudad,
        string direccionCompleta,
        string? coordenadas = null)
    {
        Provincia = provincia;
        Ciudad = ciudad;
        DireccionCompleta = direccionCompleta;
        Coordenadas = coordenadas;
    }

    /// <summary>
    /// Crea una Address validando todos los campos.
    /// </summary>
    public static Address Create(
        string provincia,
        string ciudad,
        string direccionCompleta,
        string? coordenadas = null)
    {
        // Validar provincia
        if (string.IsNullOrWhiteSpace(provincia))
            throw new InvalidValueException("ADDRESS_EMPTY","La dirección no puede estar vacía");

        if (provincia.Length > 50)
            throw new InvalidValueException("PROVINCE_TOO_LONG","La provincia no puede tener más de 50 caracteres");

        // Validar ciudad
        if (string.IsNullOrWhiteSpace(ciudad))
           throw new InvalidValueException("CITY_EMPTY","La ciudad no puede estar vacía");

        if (ciudad.Length > 100)
            throw new InvalidValueException("CITY_TOO_LONG","La ciudad no puede tener más de 100 caracteres");

        // Validar dirección completa
        if (string.IsNullOrWhiteSpace(direccionCompleta))
                throw new InvalidValueException("COMPLETE_ADDRESS_EMPTY","La dirección completa no puede estar vacía");


        if (direccionCompleta.Length < 10)
            throw new InvalidValueException("COMPLETE_ADDRESS_TOO_SHORT","La dirección debe tener al menos 10 caracteres");

        if (direccionCompleta.Length > 500)
            throw new InvalidValueException("COMPLETE_ADDRESS_TOO_LONG","La dirección no puede tener más de 500 caracteres");


        // Validar coordenadas si se proporcionan
        if (coordenadas != null && !ValidarCoordenadas(coordenadas))
            throw new InvalidValueException("INVALID_COORDINATES","Las coordenadas deben tener el formato 'lat,lng' con valores válidos");

        return new Address(
            provincia.Trim(),
            ciudad.Trim(),
            direccionCompleta.Trim(),
            coordenadas?.Trim());
    }

    /// <summary>
    /// Valida formato de coordenadas (lat,lng).
    /// </summary>
    private static bool ValidarCoordenadas(string coordenadas)
    {
        var partes = coordenadas.Split(',');
        if (partes.Length != 2) return false;

        return decimal.TryParse(partes[0].Trim(), out var lat) &&
               decimal.TryParse(partes[1].Trim(), out var lng) &&
               lat >= -90 && lat <= 90 &&
               lng >= -180 && lng <= 180;
    }

    /// <summary>
    /// Obtiene una representación de texto breve (Ciudad, Provincia).
    /// </summary>
    public string GetShortDescription() => $"{Ciudad}, {Provincia}";

    /// <summary>
    /// Verifica si tiene coordenadas geográficas.
    /// </summary>
    public bool HasCoordinates() => !string.IsNullOrWhiteSpace(Coordenadas);

    /// <summary>
    /// Componentes para igualdad del Value Object.
    /// </summary>
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Provincia.ToLowerInvariant();
        yield return Ciudad.ToLowerInvariant();
        yield return DireccionCompleta.ToLowerInvariant();
        yield return Coordenadas?.ToLowerInvariant();
    }

    /// <summary>
    /// Representación completa de la dirección.
    /// </summary>
    public override string ToString() =>
        HasCoordinates()
            ? $"{DireccionCompleta}, {Ciudad}, {Provincia} (GPS: {Coordenadas})"
            : $"{DireccionCompleta}, {Ciudad}, {Provincia}";
}
