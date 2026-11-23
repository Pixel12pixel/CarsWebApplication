
using Cars.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cars.Infrastructure.Configuration;

public class CarPhotoConfiguration : IEntityTypeConfiguration<Domain.Entities.CarPhoto>
{
    public void Configure(EntityTypeBuilder<CarPhoto> builder)
    {
        builder.ToTable("CarPhoto");
        builder.HasKey(p => p.Id);
        
        builder
            .HasOne(p => p.Car)
            .WithMany(c => c.Photos)
            .HasForeignKey(p => p.CarId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}