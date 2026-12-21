using Franz.Common.Caching.Extensions;
using Asclepius.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Asclepius.Persistence;

public static class PersistenceServiceRegistration
{
    public static IServiceCollection RegisterPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddFranzRedisCaching(options =>
        {
            options.ConnectionString = configuration.GetConnectionString("Redis");
        });

        services.AddTenantScopedCacheKeys();
        services.AddFranzMediatorCaching(configuration);

        return services;
    }
}
