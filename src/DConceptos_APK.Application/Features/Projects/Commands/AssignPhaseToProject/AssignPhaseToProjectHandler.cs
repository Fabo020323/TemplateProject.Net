namespace DConceptos_APK.Application.Features.Projects.Commands.AssignPhaseToProject;

using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para asignar una fase a un proyecto existente.
/// Valida que el proyecto exista y que la fase no esté duplicada.
/// </summary>
public sealed class AssignPhaseToProjectHandler : IRequestHandler<AssignPhaseToProjectCommand,
    Result<ProjectDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public AssignPhaseToProjectHandler(
        IProjectRepository projectRepository,
        IMapper mapper,
        IApplicationDbContext context)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
        _context = context;
    }

    public async Task<Result<ProjectDto>> Handle(
        AssignPhaseToProjectCommand request,
        CancellationToken ct)
    {
        try
        {
            // 1. Obtener el proyecto
            var project = await _projectRepository.GetByIdAsync(request.ProjectId,ct);
            if (project == null)
            {
                return Result<ProjectDto>.Failure(
                    Error.NotFound(
                        "PROJECT_NOT_FOUND",
                        $"El proyecto con ID '{request.ProjectId}' no existe"));
            }

            // 2. Asignar la fase (las validaciones de negocio están en la entidad)
            project.AddPhase(request.Phase);

            // 3. Guardar cambios (EF Core rastrea automáticamente los cambios)
            await _context.SaveChangesAsync(ct);

            // 4. Mapear a DTO y retornar
            var projectDto = _mapper.Map<ProjectDto>(project);
            return Result<ProjectDto>.Success(projectDto);
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<ProjectDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (InvalidValueException ex)
        {
            return Result<ProjectDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<ProjectDto>.Failure(
                Error.Domain(ex.ErrorCode, ex.Message));
        }
        catch (Exception ex)
        {
            return Result<ProjectDto>.Failure(
                Error.Unexpected(
                    "ASSIGN_PHASE_ERROR",
                    $"Error al asignar fase al proyecto: {ex.Message}"));
        }
    }
}