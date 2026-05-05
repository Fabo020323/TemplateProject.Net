namespace DConceptos_APK.WebApi.Contracts.Auth;

public record ResetPasswordRequestDto(string Token, string NewPassword, string ConfirmPassword);