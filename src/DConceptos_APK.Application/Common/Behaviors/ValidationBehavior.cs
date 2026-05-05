namespace DConceptos_APK.Application.Common.Behaviors;

using FluentValidation;
using MediatR;
using AppValidationException = DConceptos_APK.Application.Common.Exceptions.ValidationException;

/// <summary>
/// Behavior que valida automáticamente todos los Commands/Queries
/// usando FluentValidation antes de ejecutar el Handler.
/// Se ejecuta ANTES del Handler.
/// </summary>
/// <typeparam name="TRequest">Tipo del Command o Query</typeparam>
/// <typeparam name="TResponse">Tipo de la respuesta (generalmente Result)</typeparam>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Si no hay validadores registrados para este request, continuar
        if (!_validators.Any())
        {
            return await next();
        }

        // Crear contexto de validación
        var context = new ValidationContext<TRequest>(request);

        // Ejecutar todas las validaciones en paralelo
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        // Recolectar todos los errores de validación
        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .ToList();

        // Si hay errores, lanzar ValidationException
        if (failures.Any())
        {
            throw new AppValidationException(failures);
        }

        // Si todas las validaciones pasan, continuar con el siguiente behavior o handler
        return await next();
    }
}
