using DConceptos_APK.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DConceptos_APK.Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configuración de Entity Framework para la entidad User.
    /// Define el mapeo de ValueObjects y propiedades de dominio a la base de datos.
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);

            // Value Object - NombreCompleto
            builder.OwnsOne(
                u => u.NombreCompleto,
                nombreBuilder =>
                {
                    nombreBuilder.Property(n => n.Value)
                        .HasColumnName("NombreCompleto")
                        .HasMaxLength(200)
                        .IsRequired();
                });

            // Value Object - Email
            builder.OwnsOne(
                u => u.Email, 
                emailBuilder =>
                {
                    emailBuilder.Property(e => e.Value)
                        .HasColumnName("Email")
                        .HasMaxLength(255)
                        .IsRequired();

                    // Índice único para email
                    emailBuilder.HasIndex(e => e.Value)
                        .IsUnique()
                        .HasDatabaseName("IX_Users_Email");
                });

            // Value Object - Telefono (opcional/nullable)
            builder.OwnsOne(
                u => u.Telefono,
                telefonoBuilder =>
                {
                    telefonoBuilder.Property(t => t.Value)
                        .HasColumnName("Telefono")
                        .HasMaxLength(20)
                        .IsRequired(false); // Nullable
                });

            // Propiedades simples
            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(200); // Para bcrypt hashes

            builder.Property(u => u.AvatarUrl)
                .HasMaxLength(500)
                .IsRequired(false); // Nullable

            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.Rol)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(u => u.LastAccess)
                .IsRequired(false); // Nullable

            // Auditoría
            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired(false); // Nullable
            
            // Ignorar Domain Events
            builder.Ignore(u => u.DomainEvents);
        }
    }
}