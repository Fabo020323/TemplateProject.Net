namespace DConceptos_APK.Infrastructure.Persistence.Configurations;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

public class RequestQuoteConfiguration : IEntityTypeConfiguration<RequestQuote>
{
    public void Configure(EntityTypeBuilder<RequestQuote> builder)
    {
        builder.ToTable("RequestQuotes");

        builder.HasKey(rq => rq.Id);

        // Propiedades enum simples
        builder.Property(rq => rq.Topic)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        builder.Property(rq => rq.Place)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        builder.Property(rq => rq.Local)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        builder.Property(rq => rq.Space)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        builder.Property(rq => rq.Ubication)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        builder.Property(rq => rq.ArchitecturalStyle)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);
        
        // Colección de Especialidades (guardado como JSON)
        builder.Property<List<SpecialityToBeHired>>("_specialities")
                .HasConversion(
                    // De List<enum> a string JSON para guardar en BD
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    // De string JSON a List<enum> al leer de BD
                    v => JsonSerializer.Deserialize<List<SpecialityToBeHired>>(v, (JsonSerializerOptions?)null) ?? new List<SpecialityToBeHired>()
                )
                .HasColumnName("Specialities")
                .HasColumnType("jsonb")
                .IsRequired();
        
        // Colección de Fases (guardado como JSON)
        builder.Property<List<ProjectPhase>>("_phases")
                .HasConversion(
                    // De List<enum> a string JSON para guardar en BD
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                    // De string JSON a List<enum> al leer de BD
                    v => JsonSerializer.Deserialize<List<ProjectPhase>>(v, (JsonSerializerOptions?)null) ?? new List<ProjectPhase>()
                )
                .HasColumnName("Phases")
                .HasColumnType("jsonb")
                .IsRequired();

        builder.Property(rq => rq.ReferenceImage)
                .HasMaxLength(500);
        
        builder.Property(rq => rq.RejectionReason)
                .HasMaxLength(500);
        
        builder.Property(rq => rq.Price)
                .IsRequired()
                .HasPrecision(18, 2);
        
        builder.Property(rq => rq.RequestState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
        
        builder.Property(rq => rq.ApprovedAt);
        
        builder.Property(rq => rq.RejectedAt);
        
        builder.Property(rq => rq.ReferenceNumber)
                .IsRequired()
                .HasMaxLength(50);

        // Relación con User (Cliente)
        builder.HasOne(rq => rq.Cliente)
                .WithMany() // User no tiene colección de RequestQuotes (navegación unidireccional)
                .HasForeignKey("ClienteId") // Shadow property para FK
                .OnDelete(DeleteBehavior.Restrict) // No eliminar usuario si tiene solicitudes
                .IsRequired();

        // Ignorar Domain Events (no se persisten en BD)
        builder.Ignore(rq => rq.DomainEvents);

        // Auditoría
        builder.Property(rq => rq.CreatedAt)
                .IsRequired();

        builder.Property(rq => rq.UpdatedAt)
                .IsRequired(false);
    }
}