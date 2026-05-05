namespace DConceptos_APK.Application.Common.Interfaces;

using DConceptos_APK.Domain.Entities;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}