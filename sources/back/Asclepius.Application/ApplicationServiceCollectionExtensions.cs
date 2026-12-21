using Franz.Common.Mediator.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Asclepius.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddFranzMediatorV2Default(null, typeof(ApplicationServiceCollectionExtensions).Assembly);
        return services;
    }
}
