namespace DConceptos_APK.Application.Features.Projects.Commands.ArchiveProject;

using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Application.Common.Errors;
using DConceptos_APK.Application.Common.Interfaces;
using MediatR;
using AutoMapper;
using Microsoft.Extensions.Logging;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Domain.Exceptions;

public sealed class ArchiveProjectHandler: IRequestHandler<ArchiveProjectCommand, Result<MessageResponseDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<ArchiveProjectHandler> _logger;
    private readonly IApplicationDbContext _dbContext;
    private readonly IMapper _mapper;

    public ArchiveProjectHandler(IProjectRepository projectRepository, ILogger<ArchiveProjectHandler> logger,
     IApplicationDbContext dbContext, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _logger = logger;
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Result<MessageResponseDto>> Handle(ArchiveProjectCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando proceso de archivado para el proyecto con ID: {ProjectId}", request.ProjectId);
        try
        {
            var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
            if(project == null)
            {
                _logger.LogWarning("Proyecto con ID: {ProjectId} no encontrado", request.ProjectId);
                return Result<MessageResponseDto>.Failure(ProjectErrors.NotFound(request.ProjectId));
            }
            project.ArchiveOrDesarchiveProject(request.IsArchived, request.Reason);
            _projectRepository.Update(project);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Proyecto con ID: {ProjectId} archivado exitosamente", request.ProjectId);

            var response = new MessageResponseDto
            {
                Message = request.IsArchived ? "Proyecto archivado exitosamente" : "Proyecto desarchivado exitosamente"
            };
            return Result<MessageResponseDto>.Success(response);
        
        }catch(BusinessRuleViolationException ex)
                {
                    _logger.LogWarning(ex, "Regla de negocio violada: {Code}", ex.ErrorCode);
                    return Result<MessageResponseDto>.Failure(ProjectErrors.BusinessRuleViolation(ex.ErrorCode, ex.Message));
                }
        catch(Exception ex)
        {
            _logger.LogError(ex, "Error al archivar el proyecto con ID: {ProjectId}", request.ProjectId);
            return Result<MessageResponseDto>.Failure(ProjectErrors.UnexpectedError(ex));
        }
    }
}