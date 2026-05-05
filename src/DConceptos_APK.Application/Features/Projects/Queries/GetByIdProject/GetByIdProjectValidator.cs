namespace DConceptos_APK.Application.Features.Projects.Queries.GetByIdProject;
using FluentValidation;

public sealed class GetByIdProjectValidator: AbstractValidator<GetByIdProjectQuery>
{
    public GetByIdProjectValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El Id del proyecto es requerido.");
    }
}