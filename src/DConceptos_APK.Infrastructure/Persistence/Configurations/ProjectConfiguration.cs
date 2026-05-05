namespace DConceptos_APK.Infrastructure.Persistence.Configurations;

using DConceptos_APK.Domain.Entities;
using DConceptos_APK.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
/// Perfect example
/// <summary>
/// Configuración de Entity Framework Core para la entidad Project.
/// Define el mapeo de la tabla, propiedades, relaciones y owned entities.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        // ========== TABLA ==========
        builder.ToTable("Projects");

        // ========== CLAVE PRIMARIA ==========
        builder.HasKey(p => p.Id);

        // ========== PROPIEDADES SIMPLES ==========
        
        // Identificación
        builder.Property(p => p.ReferenceIdProject)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Name)
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        // Ubicación
        builder.Property(p => p.CompleteUbication)
            .HasMaxLength(500);

        builder.Property(p => p.AreaMetersSquared)
            .IsRequired()
            .HasPrecision(18, 2);

        // Estado y fechas
        builder.Property(p => p.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(p => p.EstimatedEndDate);

        builder.Property(p => p.ActualEndDate);

        // Archivado
        builder.Property(p => p.IsArchived)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(p => p.ArchivedAt);

        builder.Property(p => p.ArchiveReason)
            .HasMaxLength(500);

        // ========== RELACIONES ==========

        // Relación con RequestQuote (Shadow Property para FK)
        builder.Property(p => p.RequestQuoteId)
            .IsRequired();

        builder.HasOne<RequestQuote>()
            .WithMany()
            .HasForeignKey(p => p.RequestQuoteId)
            .OnDelete(DeleteBehavior.Restrict);

        // ========== OWNED ENTITIES - FASES ==========
        
        // Configuración de las fases como parte del agregado
        builder.OwnsMany(p => p.Phases, phases =>
        {
            phases.ToTable("ProjectPhases");

            phases.WithOwner()
                .HasForeignKey(phase => phase.ProjectId);

            phases.HasKey(phase => phase.Id);

            // Propiedades de PhaseProjectEntity
            phases.Property(phase => phase.ProjectPhase)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(100);

            phases.Property(phase => phase.Description)
                .HasMaxLength(500);

            phases.Property(phase => phase.PhaseState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            phases.Property(phase => phase.IsVisibleToClient)
                .IsRequired()
                .HasDefaultValue(false);
            
            phases.Property(phase => phase.StartDate);

            phases.Property(phase => phase.EndDate);

            phases.Property(phase => phase.AproximateStartDate);

            phases.Property(phase => phase.AproximateEndDate);

            phases.Property(phase => phase.ExplicationUrl)
                .HasMaxLength(500);

            // Auto-referencia para subfases (jerarquía)
            phases.OwnsMany(phase => phase.SubPhases, subPhases =>
            {
                subPhases.ToTable("ProjectSubPhases");

                subPhases.WithOwner()
                    .HasForeignKey("ParentPhaseId");

                subPhases.HasKey(subPhase => subPhase.Id);

                // Propiedades de SubPhase (mismo esquema que fase principal)
                subPhases.Property(subPhase => subPhase.ProjectPhase)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(100);

                subPhases.Property(subPhase => subPhase.Description)
                    .HasMaxLength(500);

                subPhases.Property(subPhase => subPhase.PhaseState)
                    .IsRequired()
                    .HasConversion<string>()
                    .HasMaxLength(50);

                subPhases.Property(subPhase => subPhase.IsVisibleToClient)
                    .IsRequired()
                    .HasDefaultValue(false);

                subPhases.Property(subPhase => subPhase.AproximateStartDate);

                subPhases.Property(subPhase => subPhase.AproximateEndDate);

                subPhases.Property(subPhase => subPhase.ExplicationUrl)
                    .HasMaxLength(500);

                // Configurar ValueObjects de SubPhase
                ConfigurePhaseValueObjects(subPhases);
            });

            // Configurar ValueObjects de Phase
            ConfigurePhaseValueObjects(phases);
        });

        // ========== ÍNDICES ==========
        
        // Índice único para el número de referencia
        builder.HasIndex(p => p.ReferenceIdProject)
            .IsUnique();

        // Índice para búsquedas por RequestQuoteId
        builder.HasIndex(p => p.RequestQuoteId);

        // Índice para búsquedas por estado
        builder.HasIndex(p => p.Estado);
    }

    /// <summary>
    /// Configura los ValueObjects de PhaseProjectEntity.
    /// </summary>
    private void ConfigurePhaseValueObjects<TOwner>(OwnedNavigationBuilder<TOwner, PhaseProjectEntity> builder)
        where TOwner : class
    {
        // FileReference (ValueObject)
        builder.OwnsOne(phase => phase.FileReference, fileRef =>
        {
            fileRef.Property(f => f.FileName)
                .HasColumnName("FileReference_FileName")
                .HasMaxLength(255);

            fileRef.Property(f => f.FileUrl)
                .HasColumnName("FileReference_FileUrl")
                .HasMaxLength(500);

            fileRef.Property(f => f.FileSizeBytes)
                .HasColumnName("FileReference_FileSizeBytes");

            fileRef.Property(f => f.UploadedAt)
                .HasColumnName("FileReference_UploadedAt");
        });

        // ImageReference (ValueObject)
        builder.OwnsOne(phase => phase.ImageReference, imageRef =>
        {
            imageRef.Property(i => i.ImageUrl)
                .HasColumnName("ImageReference_ImageUrl")
                .HasMaxLength(500);

            imageRef.Property(i => i.Description)
                .HasColumnName("ImageReference_Description")
                .HasMaxLength(500);

            imageRef.Property(i => i.UploadedAt)
                .HasColumnName("ImageReference_UploadedAt");
        });

        // Chat - Ignora por ahora (entidad vacía, se configurará cuando tenga propiedades)
        builder.Ignore(phase => phase.Chat);
    }
}
