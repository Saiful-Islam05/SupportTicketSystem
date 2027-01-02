using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Application.Interfaces.Services;
using SupportTicketSystem.Application.Services;

namespace SupportTicketSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISuperuserService, SuperuserService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ICategoryService, CategoryService>();

        return services;
    }
}