
namespace DConceptos_APK.WebApi.Contracts.Auth
{
    public  record class LoginRequest(
        string Email,
        string Password
    );

}