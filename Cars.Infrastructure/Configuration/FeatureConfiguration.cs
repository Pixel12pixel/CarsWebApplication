
using Cars.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cars.Infrastructure.Configuration;

public class FeatureConfiguration : IEntityTypeConfiguration<Domain.Entities.Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.ToTable("Features");
        builder.HasKey(f => f.Id);
        
        
        builder
            .Navigation(f => f.Cars)
            .HasField("_cars")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}