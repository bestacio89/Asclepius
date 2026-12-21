using Franz.Common.Caching.Extensions;
using Franz.Common.Data;
using Asclepius.Contracts.Persistence;
using Asclepius.Persistence.Persistence.Repositories;
using Asclepius.Persistence.Repositories;
using Asclepius.Persistence.Seeders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Asclepius.Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection RegisterPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAsclepiusRedisCaching(options =>
        {
            options.ConnectionString = configuration.GetConnectionString("Redis");
        });

        services.AddTenantScopedCacheKeys();
        services.AddAsclepiusMediatorCaching(configuration);

        // Explicit registrations are deterministic and Native AOT-friendly.
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<ISeeder, BookSeeder>();
        services.AddScoped<ISeeder, MemberSeeder>();

        return services;
    }
}
