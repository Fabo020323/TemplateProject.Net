namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.UpdateRequestQuote;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Domain.Entities;
using MediatR;
using DConceptos_APK.Application.Common.Dtos;
using DConceptos_APK.Application.Common;

public sealed record UpdateRequestQuoteCommand(Guid Id, Topic? Topic, double? Price, Places? Place, Locals? Local, 
Space? Space, Ubication? Ubication, ArchitecturalStyle? ArchitecturalStyle, IEnumerable<SpecialityToBeHired>? Specialities, 
IEnumerable<ProjectPhase>? Phases, string? ReferenceImage, User? Technician, bool? InspectedByTechnician): 
IRequest<Result<MessageResponseDto>>;