using AutoMapper;
using DConceptos_APK.Application.Common;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Exceptions;
using DConceptos_APK.Domain.ValueObjects;
using MediatR;
using Microsoft.EntityFrameworkCore;
using DConceptos_APK.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace DConceptos_APK.Application.Features.Users.Commands.CreateUser;

/// <summary>
/// Handler para crear un nuevo usuario en el sistema.
/// </summary>
public sealed class CreateUserCommandHandler : 
    IRequestHandler<CreateUserCommand, Result<UserDetailDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly IUserRepository _repository;
    private readonly IMapper _mapper;
    private readonly IFileManagementService _fileManagementService;
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler(
        IApplicationDbContext context,
        IPasswordService passwordService,
        IUserRepository userRepository,
        IMapper mapper,
        IFileManagementService fileManagementService,
        ILogger<CreateUserCommandHandler> logger)
    {
        _context = context;
        _passwordService = passwordService;
        _repository = userRepository;
        _mapper = mapper;
        _fileManagementService = fileManagementService;
        _logger = logger;
    }

    public async Task<Result<UserDetailDto>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // PASO 1: Crear Email value object (lanza InvalidValueException si falla)
            var email = Email.Create(request.Email);

            // PASO 2: Verificar que el email no exista
            var emailExists = await _repository.ExistsByEmailAsync(email, cancellationToken);
            if (emailExists)
                return Result<UserDetailDto>.Failure(
                    Error.Conflict(
                        "USER_EMAIL_ALREADY_EXISTS",
                        $"El email '{request.Email}' ya está registrado"));

            // PASO 3: Crear NombreCompleto value object
            var nombreCompleto = NombreCompleto.Create(request.CompleteName);

            // PASO 4: Crear Telefono value object si se proporciona
            Telefono? telefono = null;
            if (!string.IsNullOrWhiteSpace(request.Telefono))
            {
                telefono = Telefono.Create(request.Telefono);
            }

            // PASO 5: Hashear contraseña ANTES de crear usuario
            var passwordHash = _passwordService.HashPassword(request.Password);

            // PASO 6: Crear usuario con ValueObjects
            var user = User.Create(
                nombreCompleto,
                email,
                passwordHash,
                request.Rol,
                request.AvatarUrl,
                telefono);

            // PASO 7: Guardar en base de datos
            _repository.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            // PASO 8: Mapear a DTO y retornar
            var userDto = _mapper.Map<UserDetailDto>(user);
            
            // Generar URL presignada para el avatar si existe
            var avatarUrl = await _fileManagementService.GetPresignedUrlAsync(
                user.AvatarUrl,
                expiryInDays: 7,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(avatarUrl))
            {
                userDto = userDto with { AvatarUrl = avatarUrl };
            }
            
            return Result<UserDetailDto>.Success(userDto);
        }
        catch (InvalidValueException ex)
        {
            return Result<UserDetailDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<UserDetailDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<UserDetailDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
    }
}