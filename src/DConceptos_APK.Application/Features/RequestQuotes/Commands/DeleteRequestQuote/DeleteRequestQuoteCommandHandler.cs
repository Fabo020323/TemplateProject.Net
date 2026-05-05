namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.DeleteRequestQuote;

using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Repositories;
using MediatR;

/// <summary>
/// Handler para procesar el comando de eliminación de solicitud de cotización.
/// </summary>
public sealed class DeleteRequestQuoteCommandHandler 
    : IRequestHandler<DeleteRequestQuoteCommand, Result<MessageResponseDto>>
{
    private readonly IRequestQuoteRepository _requestQuoteRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IApplicationDbContext _context;

    public DeleteRequestQuoteCommandHandler(
        IRequestQuoteRepository requestQuoteRepository,
        IProjectRepository projectRepository,
        IApplicationDbContext context)
    {
        _requestQuoteRepository = requestQuoteRepository;
        _projectRepository = projectRepository;
        _context = context;
    }

    public async Task<Result<MessageResponseDto>> Handle(
        DeleteRequestQuoteCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Obtener la solicitud de cotización
        var requestQuote = await _requestQuoteRepository.GetByIdAsync(
            request.RequestQuoteId, 
            cancellationToken);

        if (requestQuote == null)
        {
            return Result<MessageResponseDto>.Failure(
                Error.NotFound(
                    "REQUEST_QUOTE_NOT_FOUND",
                    $"No se encontró la solicitud de cotización con ID {request.RequestQuoteId}"));
        }

        // 2. Validar estado usando la lógica de negocio del Domain
        var (canBeDeleted, requiresProjectCheck, errorMessage) = requestQuote.ValidateDeletion();

        if (!canBeDeleted)
        {
            return Result<MessageResponseDto>.Failure(
                Error.Validation(
                    "REQUEST_QUOTE_INVALID_STATE_FOR_DELETE",
                    errorMessage ?? "No se puede eliminar la solicitud en su estado actual"));
        }

        // 3. Si requiere verificación de proyectos, consultarlos (orquestación de Application)
        if (requiresProjectCheck)
        {
            var hasAssociatedProject = await _projectRepository.HasProjectByRequestQuoteIdAsync(
                requestQuote.Id,
                cancellationToken);

            if (hasAssociatedProject)
            {
                return Result<MessageResponseDto>.Failure(
                    Error.Validation(
                        "REQUEST_QUOTE_HAS_ASSOCIATED_PROJECT",
                        "No se puede eliminar una solicitud aprobada que tiene un proyecto asociado. " +
                        "Primero debe eliminar el proyecto."));
            }
        }

        // 4. Eliminar la solicitud
        _requestQuoteRepository.Delete(requestQuote);

        // 5. Guardar cambios
        await _context.SaveChangesAsync(cancellationToken);

        // 6. Retornar resultado
        return Result<MessageResponseDto>.Success(
            new MessageResponseDto
            {
                Message = $"Solicitud de cotización {requestQuote.ReferenceNumber} eliminada exitosamente"
            });
    }
}
