namespace DConceptos_APK.Application.Features.Projects.Commands.MarkAsCompletePhaseToProject;
using MediatR;
using DConceptos_APK.Application.Common;
using Microsoft.Extensions.Logging;
using AutoMapper;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common.Interfaces;

public sealed class MarkAsCompletePhaseToProjectHandler: IRequestHandler<MarkAsCompletePhaseToProjectCommand, Result<MessageResponseDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<MarkAsCompletePhaseToProjectHandler> _logger;

    public MarkAsCompletePhaseToProjectHandler(
        IProjectRepository projectRepository,
        IApplicationDbContext dbContext,
        IMapper mapper,
        ILogger<MarkAsCompletePhaseToProjectHandler> logger)
    {
        _projectRepository = projectRepository;
        _dbContext = dbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<MessageResponseDto>> Handle(MarkAsCompletePhaseToProjectCommand request, CancellationToken ct)
    {
        _logger.LogInformation("Iniciando proceso para marcar fase como completa. ProjectId: {ProjectId}, PhaseId: {PhaseId}", request.ProjectId, request.PhaseId);

        // 1. Obtener el proyecto con sus fases
        var project = await _projectRepository.GetByIdAsync(request.ProjectId, ct);

        if (project == null)
        {
            _logger.LogWarning("Proyecto con ID {ProjectId} no encontrado", request.ProjectId);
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
            _logger.LogWarning("Fase con ID {PhaseId} no encontrada en el proyecto {ProjectId}", request.PhaseId, request.ProjectId);
            return Result<MessageResponseDto>.Failure(
                Error.NotFound(
                    "PHASE_NOT_FOUND",
                    $"No se encontró la fase con ID {request.PhaseId} en el proyecto {request.ProjectId}"));
        }

        // 3. Marcar fase como completa usando lógica del Domain
        try
        {
            project.ChangeCurrentPhase(phase);
            _projectRepository.Update(project);
            await _dbContext.SaveChangesAsync(ct);

            var response = new MessageResponseDto
            {
                Message = $"Fase '{phase.ProjectPhase}' marcada como completa en el proyecto '{project.Name}'"
            };

            _logger.LogInformation("Fase con ID {PhaseId} marcada como completa en el proyecto {ProjectId}", request.PhaseId, request.ProjectId);
            return Result<MessageResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al marcar fase como completa. ProjectId: {ProjectId}, PhaseId: {PhaseId}", request.ProjectId, request.PhaseId);
            return Result<MessageResponseDto>.Failure(
                Error.Unexpected("MARK_COMPLETE_FAILED", "No se pudo marcar la fase como completa"));
        }
    }
    
}