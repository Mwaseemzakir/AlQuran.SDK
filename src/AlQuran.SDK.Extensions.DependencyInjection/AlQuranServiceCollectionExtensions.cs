using AlQuran.SDK;
using Microsoft.Extensions.DependencyInjection.Extensions;

// Placed in the Microsoft.Extensions.DependencyInjection namespace so AddAlQuran shows up
// next to the other Add* methods without an extra using directive.
namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// Registers AlQuran.SDK services with an <see cref="IServiceCollection"/>.
/// </summary>
public static class AlQuranServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IQuranService"/> as a singleton backed by <see cref="QuranService"/>.
    /// Calling it more than once has no further effect, and an <see cref="IQuranService"/>
    /// registered earlier (for example a test double) is kept.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="services"/> is null.</exception>
    public static IServiceCollection AddAlQuran(this IServiceCollection services)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        services.TryAddSingleton<IQuranService>(QuranService.Instance);
        return services;
    }
}
