using Microsoft.Extensions.DependencyInjection;
using Codi.Core.Http;

namespace Codi.Core.Http
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddHttpService(
            this IServiceCollection services,
            Action<HttpServiceOption>? configure = null)
        {
            var options = new HttpServiceOption();
            configure?.Invoke(options);

            var internalClientBuilder = services.AddHttpClient("DefaultClient", client =>
                {
                    if (options.Timeout.HasValue)
                        client.Timeout = options.Timeout.Value;
                })
                .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                });

            var externalClientBuilder = services.AddHttpClient("SecureClient", client =>
                {
                    if (options.Timeout.HasValue)
                        client.Timeout = options.Timeout.Value;
                });

            if (options.AddHeaderPropagation)
            {
                internalClientBuilder.AddHeaderPropagation();
                externalClientBuilder.AddHeaderPropagation();

                if (options.HeaderPropagationKeys.Count > 0)
                    services.AddHeaderPropagation(opt =>
                        options.HeaderPropagationKeys.ForEach(key => opt.Headers.Add(key)));
            }

            services.AddScoped<IHttpService, HttpService>();

            return services;
        }
    }
}
