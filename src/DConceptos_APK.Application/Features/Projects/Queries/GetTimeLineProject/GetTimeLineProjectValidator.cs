namespace DConceptos_APK.Application.Features.Projects.Queries.GetTimeLineProject;
using FluentValidation;

public sealed class GetTimeLineProjectValidator : AbstractValidator<GetTimeLineProjectQuery>
{
    public GetTimeLineProjectValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotEmpty()
            .WithMessage("El ID del proyecto es requerido")
            .WithErrorCode("PROJECT_ID_REQUIRED");
    }
}