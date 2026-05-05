namespace DConceptos_APK.Application.Features.Projects.Queries.GetByIdProject;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Application.Common.Errors;
using AutoMapper;
using MediatR;
using DConceptos_APK.Application.Common;
using Microsoft.Extensions.Logging;

public sealed class GetByIdProjectHandler: 
    IRequestHandler<GetByIdProjectQuery, Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetByIdProjectHandler> _logger;
    
    public GetByIdProjectHandler(
        IProjectRepository projectRepository, 
        IMapper mapper, 
        ILogger<GetByIdProjectHandler> logger)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _logger = logger;
    }
    public async Task<Result<ProjectDto>> Handle(GetByIdProjectQuery request, CancellationToken ct)
    {
        var projectExist = await _projectRepository.GetByIdAsync(request.Id,ct);
        if(projectExist is null)
        {
            _logger.LogWarning("Project with Id {ProjectId} not found.", request.Id);
            return Result<ProjectDto>.Failure(ProjectErrors.NotFound(request.Id));
        }
        var projectDto = _mapper.Map<ProjectDto>(projectExist);
        return Result<ProjectDto>.Success(projectDto);
        
    }
}