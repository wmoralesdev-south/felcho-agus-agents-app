using Microsoft.Extensions.DependencyInjection;

namespace Shared.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers shared cross-cutting services (placeholder for future logging, persistence, etc.).
    /// </summary>
    public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services)
    {
        return services;
    }
}
