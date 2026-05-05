namespace DConceptos_APK.Application.Features.Projects.Commands.DeleteProject;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar el comando de eliminación de proyecto.
/// </summary>
public sealed class DeleteProjectCommandHandler 
    : IRequestHandler<DeleteProjectCommand, Result<MessageResponseDto>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _context;

    public DeleteProjectCommandHandler(
        IProjectRepository projectRepository,
        IApplicationDbContext context)
    {
        _projectRepository = projectRepository;
        _context = context;
    }

    public async Task<Result<MessageResponseDto>> Handle(
        DeleteProjectCommand request,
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

        // 2. Validar estado usando la lógica de negocio del Domain
        var (canBeDeleted, errorMessage) = project.ValidateDeletion();

        if (!canBeDeleted)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(
                    "PROJECT_INVALID_STATE_FOR_DELETE",
                    errorMessage ?? "No se puede eliminar el proyecto en su estado actual"));
        }

        // 3. Eliminar el proyecto (EF Core eliminará en cascada las fases asociadas)
        _projectRepository.Delete(project);

        // 4. Guardar cambios
        await _context.SaveChangesAsync(cancellationToken);

        // 5. Retornar resultado
        return Result<MessageResponseDto>.Success(
            new MessageResponseDto
            {
                Message = $"Proyecto {project.ReferenceIdProject} eliminado exitosamente"
            });
    }
}
