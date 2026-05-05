using DConceptos_APK.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace DConceptos_APK.Infrastructure.Persistence.Configurations;
public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.ToTable("PasswordResetTokens");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();
        builder.Property(t => t.Token).IsRequired().HasMaxLength(200);
        builder.Property(t => t.CreateAt).IsRequired();
        builder.Property(t => t.ExpiresAt).IsRequired();
        builder.Property(t => t.IsUsed).IsRequired().HasDefaultValue(false);
        builder.Property(t => t.UserId).IsRequired();
        builder.Property(t => t.UsedAt).IsRequired(false);

        // Relación con User
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índice en Token para búsquedas rápidas
        builder.HasIndex(t => t.Token)
            .HasDatabaseName("IX_PasswordResetTokens_Token");
            
         builder.HasIndex(t => new { t.UserId, t.IsUsed, t.ExpiresAt })
            .HasDatabaseName("ix_password_reset_tokens_active");
    }
}