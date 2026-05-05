namespace DConceptos_APK.Application.Features.RequestQuotes.Commands.AssignTechnicianToRequestQuote;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common;
using MediatR;
public sealed record AssignTechnicianToRequestQuoteCommand(string Email,string ReferenceNumbre): 
        IRequest<Result<RequestQuoteDto>>;