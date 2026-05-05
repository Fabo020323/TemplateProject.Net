namespace DConceptos_APK.WebApi.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using DConceptos_APK.WebApi.Contracts.Auth;
using Swashbuckle.AspNetCore.Annotations;
using DConceptos_APK.Application.Features.Users.Commands.RegisterAuth;
using DConceptos_APK.Application.Common.Interfaces;
using DConceptos_APK.Application.Features.Users.Commands.Login;
using DConceptos_APK.Application.Features.Users.Commands.RequestPasswordReset;
using DConceptos_APK.Application.Features.Users.Commands.ConfirmPasswordReset;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase

{
    private readonly IMediator _mediator;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IApplicationDbContext _context;

    public AuthController(
        IMediator mediator, 
        IJwtTokenGenerator tokenGenerator,
        IApplicationDbContext context)
    {
        _mediator = mediator;
        _tokenGenerator = tokenGenerator;
        _context = context;
    }

    /// <summary>
    /// Registra un nuevo usuario en el sistema.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Autenticación y Registro de Usuarios
    /// 
    /// **USO:**
    /// Este endpoint permite el registro público de nuevos usuarios en la aplicación.
    /// El usuario proporciona sus datos básicos y se crea una cuenta con estado "IsActive = true".
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que el email no exista previamente
    /// 2. Validar formato y requisitos de contraseña
    /// 3. Hashear la contraseña con BCrypt
    /// 4. Crear entidad User con rol especificado
    /// 5. Publicar evento UserCreatedEvent
    /// 6. Generar token JWT
    /// 7. Retornar datos del usuario y token
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Email único en el sistema
    /// - Contraseña: mínimo 8 caracteres, mayúscula, minúscula, número
    /// - Nombre completo requerido
    /// - Rol válido según enum RolUser
    /// </remarks>
    /// <param name="request">Datos del usuario a registrar</param>
    /// <returns>Usuario creado con su token de autenticación</returns>
    /// <response code="200">Usuario registrado exitosamente. Retorna UserDto y token JWT.</response>
    /// <response code="400">Datos inválidos. Email duplicado o contraseña no cumple requisitos.</response>
    [HttpPost("register")]
    [SwaggerOperation(
        Summary = "Registrar nuevo usuario",
        Description = "Crea una nueva cuenta de usuario en el sistema con validación de email único y contraseña segura.",
        Tags = new[] { "Autenticación" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterAuthCommand(
            CompleteName: request.NombreCompleto,
            Email: request.Email,
            Password: request.Password,
            Role: request.Rol,
            Telefono: request.Telefono,
            AvatarUrl: request.AvatarUrl
        );
        
        var result = await _mediator.Send(command);

        if(result.IsFailure)
        {
            return BadRequest(new { error = result.Error?.Message });
        }
        
        var response = result.Value;
        return Ok(response);
    }

    /// <summary>
    /// Autentica un usuario existente y genera un token JWT.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Autenticación y Autorización
    /// 
    /// **USO:**
    /// Permite a usuarios registrados iniciar sesión proporcionando email y contraseña.
    /// Si las credenciales son válidas, retorna un token JWT para acceder a endpoints protegidos.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Buscar usuario por email
    /// 2. Verificar que el usuario exista
    /// 3. Verificar que el usuario esté activo (IsActive = true)
    /// 4. Verificar contraseña con BCrypt.Verify
    /// 5. Generar token JWT con claims (id, email, rol)
    /// 6. Retornar UserDto con token
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Usuario debe existir
    /// - Usuario debe estar activo
    /// - Contraseña debe coincidir con el hash almacenado
    /// </remarks>
    /// <param name="request">Credenciales de inicio de sesión (email y contraseña)</param>
    /// <returns>Datos del usuario autenticado y token JWT</returns>
    /// <response code="200">Login exitoso. Retorna UserDto y token de acceso.</response>
    /// <response code="401">Credenciales inválidas o usuario inactivo.</response>
    [HttpPost("login")]
    [SwaggerOperation(
        Summary = "Iniciar sesión",
        Description = "Autentica al usuario y devuelve un token JWT válido para acceder a recursos protegidos.",
        Tags = new[] { "Autenticación" }
    )]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(object), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
       var command = new LoginCommand(request.Email, request.Password);
       var result = await _mediator.Send(command);

       if(result.IsFailure)
       {
           return Unauthorized(new { error = result.Error?.Message });
       }
       var response = result.Value;
         return Ok(response);
    }

    /// <summary>
    /// Solicita recuperación de contraseña mediante envío de token por email.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Recuperación de Contraseña (Paso 1 de 2)
    /// 
    /// **USO:**
    /// Inicia el proceso de recuperación de contraseña para usuarios que olvidaron sus credenciales.
    /// Genera un token único de 6 dígitos y lo envía por email si el usuario existe y está activo.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Buscar usuario por email
    /// 2. SI usuario NO existe O está inactivo:
    ///    - Retornar 200 OK sin revelar información (evita enumeración de usuarios)
    /// 3. SI usuario existe y está activo:
    ///    - Generar token aleatorio de 6 dígitos
    ///    - Crear entidad PasswordResetToken (válido por 15 minutos)
    ///    - Guardar token en BD
    ///    - Enviar email con token
    /// 4. Retornar 200 OK con mensaje genérico
    /// ```
    /// 
    /// **SEGURIDAD:**
    /// - Siempre retorna 200 OK para evitar enumeración de usuarios
    /// - Token expira en 15 minutos
    /// - Token de un solo uso (se marca como usado al resetear)
    /// - No revela si el email existe en el sistema
    /// </remarks>
    /// <param name="request">Email del usuario que solicita recuperación</param>
    /// <returns>Mensaje de confirmación genérico</returns>
    /// <response code="200">Solicitud procesada. Si el email existe, se enviará un token.</response>
    /// <response code="400">Datos de solicitud inválidos (formato de email incorrecto).</response>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [SwaggerOperation(
        Summary = "Solicitar recuperación de contraseña",
        Description = "Genera y envía un token de 6 dígitos por email para resetear la contraseña. Por seguridad, siempre retorna éxito.",
        Tags = new[] { "Autenticación - Recuperación de Contraseña" }
    )]
    [ProducesResponseType(typeof(PasswordOperationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
    {
        var command = new RequestPasswordResetCommand(request.Email);
        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { message = result.Error?.Message });
        }

        // result.Value ya es un PasswordOperationResponseDto completo
        return Ok(result.Value);
    }

    /// <summary>
    /// Confirma el reseteo de contraseña usando el token recibido por email.
    /// </summary>
    /// <remarks>
    /// **FLUJO:** Recuperación de Contraseña (Paso 2 de 2)
    /// 
    /// **USO:**
    /// Completa el proceso de recuperación validando el token enviado por email
    /// y estableciendo una nueva contraseña para el usuario.
    /// 
    /// **PSEUDOCÓDIGO:**
    /// ```
    /// 1. Validar que NewPassword == ConfirmPassword
    /// 2. Validar requisitos de contraseña segura
    /// 3. Buscar token en BD por código
    /// 4. Validar token:
    ///    - Debe existir
    ///    - No debe estar usado (IsUsed = false)
    ///    - No debe estar expirado (ExpiresAt > UtcNow)
    /// 5. Buscar usuario asociado al token
    /// 6. Hashear nueva contraseña con BCrypt
    /// 7. Actualizar contraseña del usuario
    /// 8. Marcar token como usado
    /// 9. Publicar evento UserPasswordResetEvent
    /// 10. Retornar éxito
    /// ```
    /// 
    /// **VALIDACIONES:**
    /// - Token válido y no expirado
    /// - Contraseña cumple requisitos de seguridad
    /// - Contraseñas coinciden
    /// - Usuario existe y está activo
    /// </remarks>
    /// <param name="request">Token y nueva contraseña</param>
    /// <returns>Confirmación de cambio exitoso</returns>
    /// <response code="200">Contraseña actualizada exitosamente.</response>
    /// <response code="400">Token inválido, expirado, ya usado, o contraseña no cumple requisitos.</response>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    [SwaggerOperation(
        Summary = "Resetear contraseña con token",
        Description = "Confirma el reseteo de contraseña validando el token de 6 dígitos recibido por email y estableciendo una nueva contraseña.",
        Tags = new[] { "Autenticación - Recuperación de Contraseña" }
    )]
    [ProducesResponseType(typeof(PasswordOperationResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
    {
        var command = new ConfirmPasswordResetCommand(
            request.Token,
            request.NewPassword,
            request.ConfirmPassword
        );

        var result = await _mediator.Send(command);

        if (result.IsFailure)
        {
            return BadRequest(new { message = result.Error?.Message });
        }

        return Ok(new PasswordOperationResponseDto(
            Success: true,
            Message: result.Value
        ));
    }

}
