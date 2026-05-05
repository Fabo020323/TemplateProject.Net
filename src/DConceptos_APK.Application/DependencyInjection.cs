namespace DConceptos_APK.Application;

using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using DConceptos_APK.Application.Common.Behaviors;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Services;

/// <summary>
/// Configuración de Dependency Injection para Application Layer.
/// Registra MediatR, AutoMapper, FluentValidation y Behaviors.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra todos los servicios del Application Layer.
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>La misma colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // 1. Registrar MediatR (CQRS)
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        // 2. Registrar AutoMapper (Entity → DTO)
        services.AddAutoMapper(assembly);

        // 3. Registrar FluentValidation (Validadores)
        services.AddValidatorsFromAssembly(assembly);

        // 4. Registrar Pipeline Behaviors (en ORDEN DE EJECUCIÓN)
        // IMPORTANTE: El orden importa - se ejecutan en el orden registrado

        // 4.1. LoggingBehavior - PRIMERO: Log inicio/fin
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(LoggingBehavior<,>));

        // 4.2. ValidationBehavior - SEGUNDO: Validar antes de ejecutar
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        // 4.3. PerformanceBehavior - TERCERO: Medir rendimiento
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(PerformanceBehavior<,>));

        // 4.4. CachingBehavior - CUARTO: Cachear queries
        // Nota: Solo aplica a queries que implementen ICacheableQuery
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(CachingBehavior<,>));

        // 4.5. TransactionBehavior - ÚLTIMO: Envolver en transacción
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(TransactionBehavior<,>));

        // 5. Registrar servicios de aplicación
        services.AddScoped<IPricingService, PricingService>();

        return services;
    }
}