namespace DConceptos_APK.Application.Features.Users.Queries.GetById;
using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common.Interfaces;
using AutoMapper;
using DConceptos_APK.Domain.Repositories;
using Microsoft.Extensions.Logging;
using DConceptos_APK.Application.Common.Errors;

/// <summary>
/// Handler para obtener un usuario por su ID.
/// Usa Result Pattern para manejar errores sin excepciones.
/// La validación de Guid.Empty se realiza automáticamente por GetByIdQueryValidator (FluentValidation).
/// </summary>
/// <remarks>
/// FILOSOFÍA DE MANEJO DE ERRORES:
/// 
/// ✅ Result Pattern (usado aquí):
///    - Errores esperados (usuario no encontrado) → Result.Failure()
///    - Flujo de negocio normal → Success/Failure
///    - NO lanza excepciones
/// 
/// ✅ Excepciones de Dominio (en entidades):
///    - Violaciones de reglas de negocio → throw DomainException
///    - Validaciones de Value Objects → throw InvalidValueException
///    - Se lanzan en User.Create(), Email.Create(), etc.
/// 
/// ✅ Middleware Global (errores críticos):
///    - BD caída, timeouts, errores de infraestructura
///    - Capturado por ExceptionHandlingMiddleware (si existe)
///    - Si no existe middleware: ASP.NET Core maneja con 500
/// 
/// LOGGING:
/// - LogInformation: Inicio/fin de operación exitosa
/// - LogWarning: Usuario no encontrado, URL presignada falló
/// - LogDebug: Detalles técnicos (solo en Development)
/// - LogError: Solo en middleware global, NO aquí (Result Pattern)
/// </remarks>
public sealed class GetByIdQueryHandler : IRequestHandler<GetByIdQuery, Result<UserDetailDto>>
{
    private readonly IMapper _mapper;
    private readonly IUserRepository _repository;
    private readonly IFileManagementService _fileManagementService;
    private readonly ILogger<GetByIdQueryHandler> _logger;

    public GetByIdQueryHandler(
        IMapper mapper, 
        IUserRepository repository,
        IFileManagementService fileManagementService,
        ILogger<GetByIdQueryHandler> logger)
    {
        _mapper = mapper;
        _repository = repository;
        _fileManagementService = fileManagementService;
        _logger = logger;
    }

    public async Task<Result<UserDetailDto>> Handle(GetByIdQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Consultando usuario por ID: {UserId}", 
            request.UserId);

        // Consultar usuario en BD
        // Si el repositorio lanza excepción (BD caída), el middleware global la maneja
        var user = await _repository.GetByIdAsync(request.UserId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning(
                "Usuario no encontrado. UserId: {UserId}", 
                request.UserId);
            return Result<UserDetailDto>.Failure(UserErrors.NotFound(request.UserId));
        }

        _logger.LogDebug(
            "Usuario encontrado. UserId: {UserId}, Email: {Email}", 
            user.Id, user.Email.Value);

        var userDetailDto = _mapper.Map<UserDetailDto>(user);

        // Generar URL presignada para el avatar si existe
        if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
        {
            var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
                user.AvatarUrl,
                expiryInDays: 7,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                userDetailDto = userDetailDto with { AvatarUrl = avatarUrl };
                _logger.LogDebug(
                    "URL presignada generada para avatar. UserId: {UserId}, ObjectName: {ObjectName}", 
                    user.Id, user.AvatarUrl);
            }
            else
            {
                _logger.LogWarning(
                    "No se pudo generar URL presignada para avatar. UserId: {UserId}, ObjectName: {ObjectName}", 
                    user.Id, user.AvatarUrl);
                // Continuar sin avatar (no es crítico)
            }
        }

        _logger.LogInformation(
            "Consulta de usuario completada exitosamente. UserId: {UserId}", 
            request.UserId);

        return Result<UserDetailDto>.Success(userDetailDto);
    }
}