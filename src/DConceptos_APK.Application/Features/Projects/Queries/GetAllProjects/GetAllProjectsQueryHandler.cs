namespace DConceptos_APK.Application.Features.Projects.Queries.GetAllProjects;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Models;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

/// <summary>
/// Handler para procesar la consulta de todos los proyectos con paginación.
/// </summary>
public sealed class GetAllProjectsQueryHandler 
    : IRequestHandler<GetAllProjectsQuery, Result<PaginatedList<ProjectDto>>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<GetAllProjectsQueryHandler> _logger;

    public GetAllProjectsQueryHandler(
        IProjectRepository projectRepository,
        IMapper mapper,
        ILogger<GetAllProjectsQueryHandler> logger)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Result<PaginatedList<ProjectDto>>> Handle(
        GetAllProjectsQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Obteniendo proyectos paginados. Page: {Page}, PageSize: {PageSize}, Role: {Role}, ClientId: {ClientId}, TechnicianId: {TechnicianId}",
                request.Page, request.PageSize, request.Role ?? "Admin", request.ClientId, request.TechnicianId);

            // Obtener proyectos paginados desde el repositorio
            var (projects, totalCount) = await _projectRepository.GetPaginatedAsync(
                request.Page,
                request.PageSize,
                request.Role,
                request.SearchTerm,
                request.Estado,
                request.IsArchived,
                request.CreatedFrom,
                request.CreatedTo,
                request.SortBy,
                request.SortDescending,
                request.ClientId,
                request.TechnicianId,
                cancellationToken);

            // Mapear entidades a DTOs
            var projectDtos = _mapper.Map<List<ProjectDto>>(projects);

            // Calcular total de páginas
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // Crear resultado paginado
            var paginatedResult = new PaginatedList<ProjectDto>(
                projectDtos,
                totalCount,
                request.Page,
                totalPages);

            _logger.LogInformation(
                "Proyectos obtenidos exitosamente. Total: {TotalCount}, Páginas: {TotalPages}",
                totalCount, totalPages);

            return Result<PaginatedList<ProjectDto>>.Success(paginatedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener proyectos paginados");
            
            return Result<PaginatedList<ProjectDto>>.Failure(
                Error.Unexpected(
                    "PROJECTS_RETRIEVAL_ERROR",
                    $"Error al obtener los proyectos: {ex.Message}"));
        }
    }
}
