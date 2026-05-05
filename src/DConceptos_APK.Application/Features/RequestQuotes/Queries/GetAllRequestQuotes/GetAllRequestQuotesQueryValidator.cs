namespace DConceptos_APK.Application.Features.RequestQuotes.Queries.GetAllRequestQuotes;

using FluentValidation;

/// <summary>
/// Validador para GetAllRequestQuotesQuery.
/// </summary>
public sealed class GetAllRequestQuotesQueryValidator : AbstractValidator<GetAllRequestQuotesQuery>
{
    public GetAllRequestQuotesQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("El número de página debe ser mayor a 0");
        
        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("El tamaño de página debe ser mayor a 0")
            .LessThanOrEqualTo(100)
            .WithMessage("El tamaño de página no puede ser mayor a 100");
        
        RuleFor(x => x.SearchTerm)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm))
            .WithMessage("El término de búsqueda no puede exceder 200 caracteres");
        
        RuleFor(x => x.Status)
            .Must(status => status == null || 
                           status == "Pendiente" || 
                           status == "EnRevision" || 
                           status == "Aprobada" || 
                           status == "Rechazada")
            .WithMessage("El estado debe ser: Pendiente, EnRevision, Aprobada o Rechazada");
        
        RuleFor(x => x.SortBy)
            .Must(sortBy => sortBy == null || 
                           sortBy == "ReferenceNumber" || 
                           sortBy == "CreatedAt" || 
                           sortBy == "Price" || 
                           sortBy == "RequestState")
            .WithMessage("SortBy debe ser: ReferenceNumber, CreatedAt, Price o RequestState");
    }
}
