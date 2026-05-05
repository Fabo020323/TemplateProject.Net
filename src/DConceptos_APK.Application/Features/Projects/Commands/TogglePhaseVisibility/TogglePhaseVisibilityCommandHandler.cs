namespace DConceptos_APK.Application.Features.Projects.Commands.TogglePhaseVisibility;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar el comando de cambio de visibilidad de una fase.
/// </summary>
/// <remarks>
/// FLUJO:
/// 1. Obtener proyecto con sus fases
/// 2. Buscar la fase específica (puede ser principal o subfase)
/// 3. Validar cambio de visibilidad usando ValidateToggleVisibility() del Domain
/// 4. Ejecutar cambio de visibilidad
/// 5. Persistir cambios
/// </remarks>
public sealed class TogglePhaseVisibilityCommandHandler 
    : IRequestHandler<TogglePhaseVisibilityCommand, Result<MessageResponseDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _context;

    public TogglePhaseVisibilityCommandHandler(
        IProjectRepository projectRepository,
        IApplicationDbContext context)
    {
        _projectRepository = projectRepository;
        _context = context;
    }

    public async Task<Result<MessageResponseDto>> Handle(
        TogglePhaseVisibilityCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Obtener el proyecto con sus fases
        var project = await _projectRepository.GetByIdAsync(
            request.ProjectId,
            cancellationToken);

        if (project == null)
        {
            return Result<MessageResponseDto>.Failure(
                Error.NotFound(
                    "PROJECT_NOT_FOUND",
                    $"No se encontró el proyecto con ID {request.ProjectId}"));
        }

        // 2. Buscar la fase (puede ser principal o subfase)
        var phase = project.Phases.FirstOrDefault(p => p.Id == request.PhaseId);
        
        if (phase == null)
        {
            // Buscar en subfases
            phase = project.Phases
                .SelectMany(p => p.SubPhases)
                .FirstOrDefault(sp => sp.Id == request.PhaseId);
        }

        if (phase == null)
        {
            return Result<MessageResponseDto>.Failure(
                Error.NotFound(
                    "PHASE_NOT_FOUND",
                    $"No se encontró la fase con ID {request.PhaseId} en el proyecto"));
        }

        // 3. Validar cambio de visibilidad usando la lógica del Domain
        var (canToggle, errorMessage) = phase.ValidateToggleVisibility(request.IsVisible);

        if (!canToggle)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(
                    "PHASE_INVALID_VISIBILITY_CHANGE",
                    errorMessage ?? "No se puede cambiar la visibilidad de la fase"));
        }

        // 4. Ejecutar cambio de visibilidad
        phase.ToggleVisibility(request.IsVisible);

        // 5. Persistir cambios
        await _context.SaveChangesAsync(cancellationToken);

        // 6. Retornar resultado
        var visibilityStatus = request.IsVisible ? "visible" : "invisible";
        return Result<MessageResponseDto>.Success(
            new MessageResponseDto
            {
                Message = $"Fase '{phase.ProjectPhase}' configurada como {visibilityStatus} para el cliente"
            });
    }
}
