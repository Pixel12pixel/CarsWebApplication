
using Cars.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cars.Infrastructure.Services;

public static class FeatureSeed
{
    public static async Task SeedAsync(DataContext context)
    {
        if (await context.Features.AnyAsync())
        {
            return;
        }
        var features = new List<Feature>
        {
            new("ABS"),
            new("ESP"),
            new("Klimatyzacja"),
            new("Nawigacja"),
            new("Tempomat"),
            new("Kamera cofania"),
            new("Czujniki parkowania"),
            new("Podgrzewane fotele")
        };
        context.Features.AddRange(features);
        await context.SaveChangesAsync();
    }
}