namespace DConceptos_APK.Application.Features.Projects.Queries.GetAllProjects;

using FluentValidation;

/// <summary>
/// Validador para GetAllProjectsQuery.
/// </summary>
public sealed class GetAllProjectsQueryValidator : AbstractValidator<GetAllProjectsQuery>
{
    public GetAllProjectsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("El número de página debe ser mayor a 0")
            .WithErrorCode("INVALID_PAGE");
        
        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("El tamaño de página debe ser mayor a 0")
            .WithErrorCode("INVALID_PAGE_SIZE")
            .LessThanOrEqualTo(100)
            .WithMessage("El tamaño de página no puede ser mayor a 100")
            .WithErrorCode("PAGE_SIZE_TOO_LARGE");
        
        RuleFor(x => x.SearchTerm)
            .MaximumLength(200)
            .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm))
            .WithMessage("El término de búsqueda no puede exceder 200 caracteres")
            .WithErrorCode("SEARCH_TERM_TOO_LONG");
        
        RuleFor(x => x.Role)
            .Must(role => role == null || 
                         role == "Cliente" || 
                         role == "Tecnico" || 
                         role == "Admin" || 
                         role == "SuperAdmin")
            .WithMessage("El rol debe ser: Cliente, Tecnico, Admin o SuperAdmin")
            .WithErrorCode("INVALID_ROLE");
        
        RuleFor(x => x.SortBy)
            .Must(sortBy => sortBy == null || 
                           sortBy == "CreatedAt" || 
                           sortBy == "Name" || 
                           sortBy == "Estado" || 
                           sortBy == "UpdatedAt")
            .WithMessage("SortBy debe ser: CreatedAt, Name, Estado o UpdatedAt")
            .WithErrorCode("INVALID_SORT_BY");
        
        RuleFor(x => x.CreatedFrom)
            .LessThanOrEqualTo(x => x.CreatedTo ?? DateTime.MaxValue)
            .When(x => x.CreatedFrom.HasValue)
            .WithMessage("La fecha 'CreatedFrom' debe ser menor o igual a 'CreatedTo'")
            .WithErrorCode("INVALID_DATE_RANGE");
    }
}
