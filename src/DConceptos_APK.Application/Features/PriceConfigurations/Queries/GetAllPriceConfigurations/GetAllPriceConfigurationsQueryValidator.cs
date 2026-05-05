namespace DConceptos_APK.Application.Features.PriceConfigurations.Queries.GetAllPriceConfigurations;

using FluentValidation;

/// <summary>
/// Validador para GetAllPriceConfigurationsQuery.
/// </summary>
public sealed class GetAllPriceConfigurationsQueryValidator : AbstractValidator<GetAllPriceConfigurationsQuery>
{
    public GetAllPriceConfigurationsQueryValidator()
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
        
        RuleFor(x => x.SortBy)
            .Must(sortBy => sortBy == null || 
                           sortBy == "Name" || 
                           sortBy == "Price" || 
                           sortBy == "CreatedAt")
            .WithMessage("SortBy debe ser: Name, Price o CreatedAt");
    }
}
