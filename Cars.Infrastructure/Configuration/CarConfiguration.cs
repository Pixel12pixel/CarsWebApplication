
using Cars.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cars.Infrastructure.Configuration;

public class CarConfiguration : IEntityTypeConfiguration<Domain.Entities.Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.ToTable("Cars");
        builder.HasKey(c => c.Id);

        builder
            .HasMany(c => c.Features)
            .WithMany(f => f.Cars);
        
        builder
            .Navigation(c => c.Features)
            .HasField("_features")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}