namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetRequestQuotesByTechnician;

using FluentValidation;

/// <summary>
/// Validador para GetRequestQuotesByTechnicianQuery.
/// </summary>
/// <remarks>
/// Valida que el TechnicianId sea un GUID válido y no vacío.
/// 
/// FluentValidation se ejecuta automáticamente gracias al behavior configurado
/// en DependencyInjection (ValidationBehavior).
/// </remarks>
public sealed class GetRequestQuotesByTechnicianQueryValidator 
    : AbstractValidator<GetRequestQuotesByTechnicianQuery>
{
    public GetRequestQuotesByTechnicianQueryValidator()
    {
        RuleFor(x => x.TechnicianId)
            .NotEmpty()
            .WithMessage("El ID del técnico es requerido y no puede ser un GUID vacío")
            .WithErrorCode("TECHNICIAN_ID_REQUIRED");
    }
}
