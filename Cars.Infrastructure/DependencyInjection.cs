
using Cars.Application.Abstractions;
using Cars.Application.Abstractions.Messaging;
using Cars.Infrastructure.Repositories;
using Cars.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cars.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Missing database connection string.");

        services.AddDbContext<DataContext>(options =>
            options.UseSqlite(connectionString));


        services.AddScoped<ICarsRepository, CarsRepository>();

        services.AddScoped<ITokenService, TokenService>();
        
        services.AddScoped<IEmailService, EmailService>();
        
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        
        services.AddScoped<IFeatureRepository, FeatureRepository>();
        
        return services;
    }
}