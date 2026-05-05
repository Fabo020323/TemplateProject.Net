namespace DConceptos_APK.Application.Features.Projects.Queries.GetTimeLineProject;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;
using AutoMapper;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Errors;

public sealed class GetTimeLineProjectHandler: IRequestHandler<GetTimeLineProjectQuery, Result<List<TimeLinePhasesProjectDto>>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<GetTimeLineProjectHandler> _logger;
    private readonly IMapper _mapper;

    public GetTimeLineProjectHandler(IProjectRepository projectRepository, ILogger<GetTimeLineProjectHandler> logger,
     IApplicationDbContext dbContext, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _logger = logger;
        _mapper = mapper;
    }

    public async Task<Result<List<TimeLinePhasesProjectDto>>> Handle(GetTimeLineProjectQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando obtención de la línea de tiempo del proyecto con ID: {ProjectId}", request.ProjectId);
        try
        {
            var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
            if(project == null)
            {
                _logger.LogWarning("Proyecto con ID: {ProjectId} no encontrado", request.ProjectId);
                return Result<List<TimeLinePhasesProjectDto>>.Failure(ProjectErrors.NotFound(request.ProjectId));
            }
            var timeLinePhases = project.TimeLinePhases();
            if(timeLinePhases == null || timeLinePhases.Count == 0)
            {
                _logger.LogInformation("No se encontraron fases para el proyecto con ID: {ProjectId}", request.ProjectId);
                return Result<List<TimeLinePhasesProjectDto>>.Failure(ProjectErrors.PhasesNotFound(request.ProjectId));
            }
            var timeLinePhasesDto = _mapper.Map<List<TimeLinePhasesProjectDto>>(timeLinePhases);
            return Result<List<TimeLinePhasesProjectDto>>.Success(timeLinePhasesDto);
        
        }catch(Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la línea de tiempo del proyecto con ID: {ProjectId}", request.ProjectId);
            return Result<List<TimeLinePhasesProjectDto>>.Failure(ProjectErrors.UnexpectedError(ex));
        }
    }
    
}