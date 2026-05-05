using DConceptos_APK.Domain.Common;
using DConceptos_APK.Domain.Events.PasswordResetToken;

namespace DConceptos_APK.Domain.Entities;

public sealed class PasswordResetToken: BaseEntity
{
    public string Token { get; private set; } = string.Empty;
    public DateTime CreateAt {get; private set;}
    public DateTime ExpiresAt {get; private set;}
    public bool IsUsed {get ;set;} 
    public Guid UserId {get;private set;}
    public DateTime? UsedAt {get;private set;}


    public PasswordResetToken(Guid userId, DateTime expiresAt,string token)
    {
        UserId = userId;
        CreateAt = DateTime.UtcNow;
        ExpiresAt =expiresAt;
        Token = token;
        IsUsed = false;
        UsedAt = null;
    }

    public static PasswordResetToken Create(Guid userId, string userEmail, int expirationMinutes = 60)
    {
        var now = DateTime.UtcNow;
        var token = Guid.NewGuid().ToString();

        var passwordResetToken = new PasswordResetToken(
            userId: userId,
            token: token,
            expiresAt: now.AddMinutes(expirationMinutes)
        )
        {
            Id = Guid.NewGuid()
        };

        // Publicar evento para enviar email
        passwordResetToken.AddDomainEvent(
            new PasswordResetTokenCreatedEvent(userId, userEmail, token));

        return passwordResetToken;
    }

    public bool IsValid(DateTime currentTime)
    {
        return !IsUsed && currentTime <= ExpiresAt;
    }

    public void MarkUsed()
    {
        if(IsUsed)
            throw new InvalidOperationException("El token ya fue utilizado");
        IsUsed = true;
        UsedAt = DateTime.UtcNow;
    }

    public bool IsExpired(DateTime currentTime)
    {
        return currentTime > ExpiresAt;
    }

    public TimeSpan GetRemainingTime(DateTime currentTime)
    => ExpiresAt > currentTime ? ExpiresAt - currentTime : TimeSpan.Zero;
    
}