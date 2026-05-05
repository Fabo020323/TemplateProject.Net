namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByClient;

using FluentValidation;

/// <summary>
/// Validador para GetRequestQuotesByClientQuery.
/// </summary>
/// <remarks>
/// Valida que el ClientId sea un GUID válido y no vacío.
/// 
/// FluentValidation se ejecuta automáticamente gracias al behavior configurado
/// en DependencyInjection (ValidationBehavior).
/// </remarks>
public sealed class GetRequestQuotesByClientQueryValidator 
    : AbstractValidator<GetRequestQuotesByClientQuery>
{
    public GetRequestQuotesByClientQueryValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty()
            .WithMessage("El ID del cliente es requerido y no puede ser un GUID vacío")
            .WithErrorCode("CLIENT_ID_REQUIRED");
    }
}
