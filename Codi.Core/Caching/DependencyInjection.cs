using Microsoft.Extensions.DependencyInjection;

namespace Codi.Core.Caching
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCacheService(this IServiceCollection services, Action<CacheServiceOptions>? configure = null)
        {
            var options = new CacheServiceOptions();
            configure?.Invoke(options);

            services.AddMemoryCache(opts =>
            {
                if (options.SizeLimit.HasValue)
                    opts.SizeLimit = options.SizeLimit.Value;
            });

            services.Configure<CacheServiceOptions>(opts =>
            {
                opts.AbsoluteExpirationMinutes = options.AbsoluteExpirationMinutes;
                opts.SizeLimit = options.SizeLimit;
            });

            services.AddScoped<ICacheService, CacheInMemoryService>();

            return services;
        }
    }
}
