namespace DConceptos_APK.Application.Features.Projects.Commands.UpdateProject;
using MediatR;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using Microsoft.Extensions.Logging;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Common.Errors;
using AutoMapper;
using DConceptos_APK.Domain.Exceptions;

public sealed class UpdateProjectHandler: IRequestHandler<UpdateProjectCommand, Result<ProjectDto>>{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<UpdateProjectHandler> _logger;
    private readonly IApplicationDbContext _dbContext;
    private readonly IMapper _mapper;

    public UpdateProjectHandler(IProjectRepository projectRepository, ILogger<UpdateProjectHandler> logger,
     IApplicationDbContext dbContext, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _logger = logger;
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Result<ProjectDto>> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando actualización del proyecto con ID: {ProjectId}", request.ProjectId);
        try
        {
            var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
            if(project == null)
            {
                _logger.LogWarning("Proyecto con ID: {ProjectId} no encontrado", request.ProjectId);
                return Result<ProjectDto>.Failure(ProjectErrors.NotFound(request.ProjectId));
            }
            _logger.LogInformation("Actualizando campos del proyecto con ID: {ProjectId}", request.ProjectId);
            project.UpdateProject(
                    name: request.Name,
                    description: request.Description,
                    completeUbication: request.CompleteUbication,
                    areaMetersSquared: request.AreaMetersSquared,
                    estimatedEndDate: request.EstimatedEndDate,
                    actualEndDate: request.ActualEndDate
                );    
            
            _projectRepository.Update(project);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Proyecto con ID: {ProjectId} actualizado exitosamente", request.ProjectId);

            var projectDto = _mapper.Map<ProjectDto>(project);
            return Result<ProjectDto>.Success(projectDto);
        
        }catch(InvalidValueException ex)
        {
            _logger.LogError(ex, "Error de validación al actualizar el proyecto con ID: {ProjectId}", request.ProjectId);
            return Result<ProjectDto>.Failure(ProjectErrors.ValidationError(ex.Message));
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al actualizar el proyecto con ID: {ProjectId}", request.ProjectId);
            return Result<ProjectDto>.Failure(ProjectErrors.UnexpectedError(ex));
        }

      
    }

}