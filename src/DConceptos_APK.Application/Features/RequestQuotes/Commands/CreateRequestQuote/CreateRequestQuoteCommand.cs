namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.CreateRequestQuote;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Domain.Enums;
using DConceptos_APK.Application.DTOs;
using MediatR;
using DConceptos_APK.Domain.Entities;

public sealed record CreateRequestQuoteCommand
(Topic Topic, Places Place, Locals Local, Space Space, Ubication Ubication,
List<SpecialityToBeHired> SpecialityToBeHireds, User Client, User technical,
List<ProjectPhase> ProjectPhases, ArchitecturalStyle ArchitecturalStyle, string? ReferenceImage):
IRequest<Result<RequestQuoteDto>>;