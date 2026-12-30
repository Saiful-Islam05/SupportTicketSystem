using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Application.Interfaces.Services;

namespace SupportTicketSystem.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Create the database / apply migrations automatically.
        await context.Database.MigrateAsync();

        // Create the Superuser (only if none exists yet).
        var superuserService = services.GetRequiredService<ISuperuserService>();

        await superuserService.EnsureSuperuserAsync(
            configuration["Superuser:FullName"] ?? "Super User",
            configuration["Superuser:Email"] ?? throw new InvalidOperationException("Superuser:Email is missing in appsettings.json."),
            configuration["Superuser:Password"] ?? throw new InvalidOperationException("Superuser:Password is missing in appsettings.json."));
    }
}