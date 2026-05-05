namespace DConceptos_APK.Application.Features.Projects.Commands.ChangeProjectState;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar el comando de cambio de estado de proyecto.
/// </summary>
/// <remarks>
/// FLUJO:
/// 1. Obtener proyecto
/// 2. Validar cambio de estado usando ValidateStateChange() del Domain
/// 3. Si RequiresDeletion = true (Cancelado), eliminar el proyecto
/// 4. Si no, ejecutar cambio de estado
/// 5. Persistir cambios
/// </remarks>
public sealed class ChangeProjectStateCommandHandler 
    : IRequestHandler<ChangeProjectStateCommand, Result<MessageResponseDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _context;

    public ChangeProjectStateCommandHandler(
        IProjectRepository projectRepository,
        IApplicationDbContext context)
    {
        _projectRepository = projectRepository;
        _context = context;
    }

    public async Task<Result<MessageResponseDto>> Handle(
        ChangeProjectStateCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Obtener el proyecto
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

        // 2. Validar cambio de estado usando la lógica del Domain
        var (canChangeState, requiresDeletion, errorMessage) = project.ValidateStateChange(request.NewState);

        if (!canChangeState)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(
                    "PROJECT_INVALID_STATE_CHANGE",
                    errorMessage ?? "No se puede cambiar el estado del proyecto"));
        }

        // 3. Si el estado es Cancelado, eliminar el proyecto
        if (requiresDeletion)
        {
            _projectRepository.Delete(project);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<MessageResponseDto>.Success(
                new MessageResponseDto
                {
                    Message = $"Proyecto {project.ReferenceIdProject} cancelado y eliminado exitosamente"
                });
        }

        // 4. Ejecutar cambio de estado
        project.ChangeState(request.NewState);

        // 5. Persistir cambios
        await _context.SaveChangesAsync(cancellationToken);

        // 6. Retornar resultado
        return Result<MessageResponseDto>.Success(
            new MessageResponseDto
            {
                Message = $"Estado del proyecto {project.ReferenceIdProject} cambiado exitosamente a {request.NewState}"
            });
    }
}
