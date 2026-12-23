using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Eia.HttpClients.Registrars;
using Soenneker.Eia.OpenApiClientUtil.Abstract;

namespace Soenneker.Eia.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class EiaOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="EiaOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddEiaOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddEiaOpenApiHttpClientAsSingleton()
                .TryAddSingleton<IEiaOpenApiClientUtil, EiaOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="EiaOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddEiaOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddEiaOpenApiHttpClientAsSingleton()
                .TryAddScoped<IEiaOpenApiClientUtil, EiaOpenApiClientUtil>();

        return services;
    }
}
