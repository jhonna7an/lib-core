using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection AddGlobalExceptionHandler(this IServiceCollection services, Action<GlobalExceptionHandlerOptions> setupAction)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            if (setupAction == null)
                throw new ArgumentNullException(nameof(setupAction));

            services.AddScoped<GlobalExceptionHandlerOptions>();
            services.Configure(setupAction);
            services.PostConfigure<GlobalExceptionHandlerOptions>(options =>
            {
                if (options.EnableCustomizeHttpStatus && !options.CustomizeErrorHttpStatus.HasValue)
                    throw new InvalidOperationException("No se asignó el valor del status customizado");

                options.SerializerOptions ??= new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };
            });

            services.AddScoped<IExceptionHandlerFactory, ExceptionHandlerFactory>();
            services.AddScoped<IBaseActionExceptionHandler, BaseActionExceptionHandler>();
            services.AddScoped<IUnhandledExceptionHandler, UnhandledExceptionHandler>();

            return services;
        }

        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(appError =>
            {
                appError.Run(async context =>
                {
                    context.Response.ContentType = "application/json";

                    var contextFeature = context.Features.Get<IExceptionHandlerFeature>();
                    if (contextFeature != null)
                    {
                        var factory = context.RequestServices.GetRequiredService<IExceptionHandlerFactory>();
                        var handler = factory.CreateHandler(contextFeature.Error);
                        await handler.HandleException(contextFeature, context);
                    }
                });
            });

            return app;
        }
    }
}
