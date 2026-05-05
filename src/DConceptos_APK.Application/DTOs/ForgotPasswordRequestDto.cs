namespace DConceptos_APK.Application.DTOs;

/// <summary>
/// DTO para solicitud de recuperación de contraseña.
/// </summary>
public record ForgotPasswordRequestDto(string Email);

/// <summary>
/// DTO para resetear contraseña con token.
/// </summary>
public record ResetPasswordRequestDto(
    string Token,
    string NewPassword,
    string ConfirmPassword);

/// <summary>
/// DTO de respuesta genérica para operaciones de password.
/// </summary>
public record PasswordOperationResponseDto(
    bool Success,
    string Message);