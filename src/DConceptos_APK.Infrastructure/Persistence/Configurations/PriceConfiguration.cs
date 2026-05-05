namespace DConceptos_APK.Infrastructure.Persistence.Configurations;
using DConceptos_APK.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


public class PriceConfigurationConfiguration :
 IEntityTypeConfiguration<PriceConfiguration>
{
    public void Configure(EntityTypeBuilder<PriceConfiguration> builder)
    {
        builder.HasKey(pc => pc.Id);
        builder.Property(pc => pc.Name).IsRequired().HasMaxLength(100);
        builder.Property(pc => pc.Price).IsRequired().HasPrecision(18, 2);
        builder.Ignore(rq => rq.DomainEvents);

    }
}