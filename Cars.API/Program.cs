using Cars.API.Middlewares;
using Cars.Application;
using Cars.Infrastructure;
using Cars.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace Cars.API;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        builder.Services.AddApplication(builder.Configuration);
        builder.Services.AddPresentation(builder.Configuration);
        builder.Services.AddInfrastructure(builder.Configuration);
        
        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<DataContext>();
            await context.Database.MigrateAsync();
            await Seed.SeedData(context);
            //await IdentitySeed.SeedAsync(scope.ServiceProvider);
            await FeatureSeed.SeedAsync(context);
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseMiddleware<ApiExceptionMiddleware>();
        
        app.UseAuthorization();

        app.UseCors("ReactApp");
        app.UseStaticFiles();
        app.MapControllers();
        
        await app.RunAsync();
    }
}