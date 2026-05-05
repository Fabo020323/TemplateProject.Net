namespace DConceptos_APK.Application.Services;

using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using Microsoft.Extensions.Logging;

/// <summary>
/// Servicio para cálculo de precios de solicitudes de cotización.
/// Obtiene multiplicadores y valores base desde PriceConfiguration (BD).
/// </summary>
public class PricingService : IPricingService
{
    private readonly IPriceConfigurationRepository _priceConfigRepo;
    private readonly ILogger<PricingService> _logger;

    public PricingService(
        IPriceConfigurationRepository priceConfigRepo,
        ILogger<PricingService> logger)
    {
        _priceConfigRepo = priceConfigRepo;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<double> CalculatePriceAsync(
        Topic topic,
        Space space,
        IEnumerable<SpecialityToBeHired> specialities,
        IEnumerable<ProjectPhase> phases,
        ArchitecturalStyle style,
        Ubication ubication,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // 1. Obtener valor base del espacio
            var spaceValue = await GetSpaceValueAsync(topic, space, cancellationToken);

            // 2. Calcular multiplicador de especialidades (suma)
            var specialitiesMultiplier = await GetSpecialitiesMultiplierAsync(specialities, cancellationToken);

            // 3. Calcular multiplicador de fases (multiplicación acumulativa)
            var phasesMultiplier = await GetPhasesMultiplierAsync(phases, cancellationToken);

            // 4. Obtener multiplicador de estilo
            var styleMultiplier = await GetStyleMultiplierAsync(style, cancellationToken);

            // 5. Obtener valor adicional de ubicación
            var ubicationValue = await GetUbicationValueAsync(ubication, cancellationToken);

            // Fórmula: (Espacio × Especialidades × Fases × Estilo) + Ubicación
            var finalPrice = (spaceValue * specialitiesMultiplier * phasesMultiplier * styleMultiplier) + ubicationValue;

            _logger.LogInformation(
                "Precio calculado: {Price}. Espacio: {Space}, Especialidades: {Specialities}, Fases: {Phases}, Estilo: {Style}, Ubicación: {Ubication}",
                finalPrice, spaceValue, specialitiesMultiplier, phasesMultiplier, styleMultiplier, ubicationValue);

            return finalPrice;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular precio");
            throw new InvalidOperationException("Error al calcular el precio aproximado", ex);
        }
    }

    private async Task<double> GetSpaceValueAsync(Topic topic, Space space, CancellationToken ct)
    {
        var configName = GetEnumMemberValue(space);
        var config = await _priceConfigRepo.GetByNameAsync(configName);
        
        if (config == null)
        {
            _logger.LogWarning("Configuración no encontrada: {ConfigName}", configName);
            throw new InvalidOperationException($"Configuración de precio no encontrada: {configName}");
        }

        return config.Price;
    }

    private async Task<double> GetSpecialitiesMultiplierAsync(IEnumerable<SpecialityToBeHired> specialities, CancellationToken ct)
    {
        double total = 0.0;

        foreach (var speciality in specialities)
        {
            var configName = GetEnumMemberValue(speciality);
            var config = await _priceConfigRepo.GetByNameAsync(configName);

            if (config == null)
            {
                _logger.LogWarning("Configuración de especialidad no encontrada: {ConfigName}", configName);
                total += 1.0; // Valor por defecto
            }
            else
            {
                total += config.Price;
            }
        }

        return total > 0 ? total : 1.0;
    }

    private async Task<double> GetPhasesMultiplierAsync(IEnumerable<ProjectPhase> phases, CancellationToken ct)
    {
        double multiplier = 1.0; // Empezar en 1 para multiplicación

        foreach (var phase in phases)
        {
            var configName = GetEnumMemberValue(phase);
            var config = await _priceConfigRepo.GetByNameAsync(configName);

            if (config == null)
            {
                _logger.LogWarning("Configuración de fase no encontrada: {ConfigName}", configName);
                multiplier *= 1.0; // Valor por defecto
            }
            else
            {
                multiplier *= config.Price;
            }
        }

        return multiplier;
    }

    private async Task<double> GetStyleMultiplierAsync(ArchitecturalStyle style, CancellationToken ct)
    {
        var configName = GetEnumMemberValue(style);
        var config = await _priceConfigRepo.GetByNameAsync(configName);

        if (config == null)
        {
            _logger.LogWarning("Configuración de estilo no encontrada: {ConfigName}", configName);
            return 1.0; // Valor por defecto
        }

        return config.Price;
    }

    private async Task<double> GetUbicationValueAsync(Ubication ubication, CancellationToken ct)
    {
        var configName = GetEnumMemberValue(ubication);
        var config = await _priceConfigRepo.GetByNameAsync(configName);

        if (config == null)
        {
            _logger.LogWarning("Configuración de ubicación no encontrada: {ConfigName}", configName);
            return 0.0; // Valor por defecto
        }

        return config.Price;
    }

    /// <summary>
    /// Obtiene el valor string del atributo EnumMember de un enum.
    /// </summary>
    private static string GetEnumMemberValue<TEnum>(TEnum enumValue) where TEnum : Enum
    {
        var type = enumValue.GetType();
        var memberInfo = type.GetMember(enumValue.ToString());
        
        if (memberInfo.Length > 0)
        {
            var attribute = memberInfo[0].GetCustomAttributes(typeof(System.Runtime.Serialization.EnumMemberAttribute), false)
                .FirstOrDefault() as System.Runtime.Serialization.EnumMemberAttribute;
            
            if (attribute != null)
            {
                return attribute.Value ?? enumValue.ToString();
            }
        }
        
        return enumValue.ToString();
    }
}
