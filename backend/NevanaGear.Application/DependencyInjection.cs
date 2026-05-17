using Microsoft.Extensions.DependencyInjection;
using NevanaGear.Application.Services;

namespace NevanaGear.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<StorageLocationService>();
        services.AddScoped<CollaboratorService>();
        services.AddScoped<ToolService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<ReportService>();

        return services;
    }
}
