using MediatR;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Application.Common.Errors;

namespace DConceptos_APK.Application.Features.Users.Commands.Login;

/// <summary>
/// Handler para autenticar usuarios y generar tokens JWT.
/// </summary>
public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IDateTime _dateTime;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IPasswordService _password;
    private readonly IUserRepository _repository;
    private readonly IFileManagementService _fileService;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IDateTime dateTime,
        IJwtTokenGenerator jwt,
        IPasswordService password,
        IUserRepository repository,
        IFileManagementService fileService)
    {
        _context = context;
        _dateTime = dateTime;
        _jwt = jwt;
        _password = password;
        _repository = repository;
        _fileService = fileService;
    }

    public async Task<Result<LoginResponseDto>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Crear Email value object (lanza InvalidValueException si falla)
            var email = Email.Create(request.Email);

            // 2. Buscar usuario por email
            var user = await _repository
                .GetByEmailAsync(email);

            if (user == null)
                return Result<LoginResponseDto>.Failure(
                    UserErrors.EmailNotFound(request.Email));

            // 3. Verificar contraseña
            var passwordVerified = _password.VerifyPassword(user.PasswordHash, request.Password);

            if (!passwordVerified)
                return Result<LoginResponseDto>.Failure(
                    UserErrors.InvalidCredentials());

            // 4. Verificar que el usuario esté activo
            if (!user.IsActive)
                return Result<LoginResponseDto>.Failure(
                    UserErrors.InactiveUser());

            // 5. Generar JWT token
            var token = _jwt.GenerateToken(user);

            // 6. Registrar último acceso
            user.RecordLastLogin(_dateTime.UtcNow);
            await _context.SaveChangesAsync(cancellationToken);

            var avatarUrl = await _fileService.GetPresignedUrlAsync(user.AvatarUrl, expiryInDays: 7, cancellationToken);

            // 7. Construir respuesta (NO usar AutoMapper, se construye manualmente)
            var response = new LoginResponseDto(
                Token: token,
                UserId: user.Id,
                Email: email.Value,
                CompleteName: user.NombreCompleto.Value,
                Role: user.Rol,
                ExpiresAt: _dateTime.UtcNow.AddHours(24),
                Phone: user.Telefono?.Value ?? string.Empty,
                AvatarUrl: avatarUrl ?? string.Empty
            );

            return Result<LoginResponseDto>.Success(response);
        }
        catch (InvalidValueException ex)
        {
            return Result<LoginResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<LoginResponseDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<LoginResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
    }
}