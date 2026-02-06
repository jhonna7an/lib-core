using Microsoft.Extensions.DependencyInjection;

namespace Codi.Core.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddEnvironmentService(this IServiceCollection services)
        {
            services.AddScoped<IEnvironmentService, EnvironmentService>();

            return services;
        }
    }
}
