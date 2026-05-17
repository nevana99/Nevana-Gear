using Dapper;
using Microsoft.Extensions.DependencyInjection;
using NevanaGear.Application.Interfaces;
using NevanaGear.Infrastructure.Auth;
using NevanaGear.Infrastructure.Data;
using NevanaGear.Infrastructure.Exports;
using NevanaGear.Infrastructure.Repositories;

namespace NevanaGear.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddSingleton<DbConnectionFactory>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStorageLocationRepository, StorageLocationRepository>();
        services.AddScoped<ICollaboratorRepository, CollaboratorRepository>();
        services.AddScoped<IToolRepository, ToolRepository>();
        services.AddScoped<IToolMovementRepository, ToolMovementRepository>();
        services.AddSingleton<IPasswordHasher, Argon2PasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddSingleton<IReportExporter, ExcelReportExporter>();

        return services;
    }
}
