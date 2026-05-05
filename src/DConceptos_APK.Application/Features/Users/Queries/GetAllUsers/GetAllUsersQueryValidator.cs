namespace DConceptos_APK.Application.Features.Users.Queries.GetAllUsers;

using FluentValidation;

/// <summary>
/// Validador para GetAllUsersQuery.
/// </summary>
public sealed class GetAllUsersQueryValidator : AbstractValidator<GetAllUsersQuery>
{
    public GetAllUsersQueryValidator()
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
        
        RuleFor(x => x.Role)
            .Must(role => role == null || 
                         role == "SuperAdmin" || 
                         role == "Admin" || 
                         role == "ProfesionalTecnico" || 
                         role == "Cliente")
            .WithMessage("El rol debe ser: SuperAdmin, Admin, ProfesionalTecnico o Cliente");
        
        RuleFor(x => x.SortBy)
            .Must(sortBy => sortBy == null || 
                           sortBy == "NombreCompleto" || 
                           sortBy == "Email" || 
                           sortBy == "FechaCreacion")
            .WithMessage("SortBy debe ser: NombreCompleto, Email o FechaCreacion");
        
        RuleFor(x => x.CreatedTo)
            .GreaterThanOrEqualTo(x => x.CreatedFrom)
            .When(x => x.CreatedFrom.HasValue && x.CreatedTo.HasValue)
            .WithMessage("La fecha 'hasta' debe ser mayor o igual a la fecha 'desde'");
    }
}
