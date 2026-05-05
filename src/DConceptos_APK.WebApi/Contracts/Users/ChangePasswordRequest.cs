namespace DConceptos_APK.WebApi.Contracts.Users;

public record ChangePasswordRequest(string NewPassword, string ConfirmNewPassword, string CurrentPassword);