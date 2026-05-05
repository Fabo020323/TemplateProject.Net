using DConceptos_APK.Application.Common;
using MediatR;
using DConceptos_APK.Application.DTOs;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Domain.Repositories;
using DConceptos_APK.Domain.ValueObjects;
using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Exceptions;
namespace DConceptos_APK.Application.Features.Users.Commands.RegisterAuth;


public sealed class RegisterAuthHandler: 
IRequestHandler<RegisterAuthCommand, Result<RegisterResponseDto>>
{
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IUserRepository  _repository;
    private readonly IApplicationDbContext _context;
    
    public RegisterAuthHandler(IPasswordService passwordService,
     IJwtTokenGenerator tokenGenerator, 
     IUserRepository repository,
     IApplicationDbContext context)
    {
        _repository = repository;
        _passwordService = passwordService;
        _tokenGenerator = tokenGenerator;
        _context = context;
    }
   
   
    public async Task<Result<RegisterResponseDto>> Handle(RegisterAuthCommand request , CancellationToken cancellationToken )
    {
        try
        {
            // PASO 1: Crear Email value object (lanza InvalidValueException si falla)
            var email = Email.Create(request.Email);

            // PASO 2: Verificar que el email no exista
            var emailExists = await _repository.ExistsByEmailAsync(email, cancellationToken);
            if (emailExists)
                return Result<RegisterResponseDto>.Failure(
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

            // PASO 5: Hashear contraseña
            var passwordHash = _passwordService.HashPassword(request.Password);

            // PASO 6: Crear usuario con ValueObjects
            var user = User.Create(
                nombreCompleto,
                email,
                passwordHash,
                request.Role,
                request.AvatarUrl,
                telefono
            );    

            // PASO 7: Guardar en base de datos
            _repository.Add(user);
            await _context.SaveChangesAsync(cancellationToken);

            // PASO 8: Generar token JWT
            var token = _tokenGenerator.GenerateToken(user);

            // PASO 9: Construir respuesta
            var response = new RegisterResponseDto
            (
                UserId : user.Id,
                Token : token,
                Email : user.Email.Value,
                CompleteName : user.NombreCompleto.Value,
                Role : user.Rol,
                CreatedAt : user.CreatedAt,
                ExpiresAt : DateTime.UtcNow.AddHours(12)
            );

            return Result<RegisterResponseDto>.Success(response);
        }
        catch (InvalidValueException ex)
        {
            return Result<RegisterResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
        catch (BusinessRuleViolationException ex)
        {
            return Result<RegisterResponseDto>.Failure(
                Error.BusinessRule(ex.ErrorCode, ex.Message));
        }
        catch (DomainException ex)
        {
            return Result<RegisterResponseDto>.Failure(
                Error.Validation(ex.ErrorCode, ex.Message));
        }
            
    }
}