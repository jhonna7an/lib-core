using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Text.Json;

namespace Codi.Core.Json
{
    public static class DependencyInjection
    {
        #region IMvcBuilder extensions (configura MVC + JsonHandler)

        /// <summary>
        /// Configura Newtonsoft.Json para MVC y JsonHandler.
        /// </summary>
        public static IMvcBuilder AddCodiNewtonsoftJson(
            this IMvcBuilder builder,
            Action<JsonSerializerSettings>? configure = null)
        {
            var settings = new JsonSerializerSettings();
            configure?.Invoke(settings);

            builder.AddNewtonsoftJson(options =>
            {
                CopyNewtonsoftSettings(settings, options.SerializerSettings);
            });

            JsonHandler.Configure(new NewtonsoftJsonSerializer(settings));

            return builder;
        }

        /// <summary>
        /// Configura System.Text.Json para MVC y JsonHandler.
        /// </summary>
        public static IMvcBuilder AddCodiSystemTextJson(
            this IMvcBuilder builder,
            Action<JsonSerializerOptions>? configure = null)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            configure?.Invoke(options);

            builder.AddJsonOptions(mvcOptions =>
            {
                CopySystemTextJsonOptions(options, mvcOptions.JsonSerializerOptions);
            });

            JsonHandler.Configure(new SystemTextJsonSerializer(options));

            return builder;
        }

        #endregion

        #region IServiceCollection extensions (solo JsonHandler)

        /// <summary>
        /// Configura System.Text.Json solo para JsonHandler (sin MVC).
        /// </summary>
        public static IServiceCollection UseSystemTextJson(
            this IServiceCollection services,
            Action<JsonSerializerOptions>? configure = null)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            configure?.Invoke(options);

            JsonHandler.Configure(new SystemTextJsonSerializer(options));

            return services;
        }

        /// <summary>
        /// Configura Newtonsoft.Json solo para JsonHandler (sin MVC).
        /// </summary>
        public static IServiceCollection UseNewtonsoftJson(
            this IServiceCollection services,
            Action<JsonSerializerSettings>? configure = null)
        {
            var settings = new JsonSerializerSettings();

            configure?.Invoke(settings);

            JsonHandler.Configure(new NewtonsoftJsonSerializer(settings));

            return services;
        }

        /// <summary>
        /// Configura un serializador JSON personalizado.
        /// </summary>
        public static IServiceCollection UseJsonSerializer(
            this IServiceCollection services,
            IJsonSerializer serializer)
        {
            ArgumentNullException.ThrowIfNull(serializer);

            JsonHandler.Configure(serializer);

            return services;
        }

        #endregion

        #region Private helpers

        private static void CopyNewtonsoftSettings(JsonSerializerSettings source, JsonSerializerSettings target)
        {
            target.ContractResolver = source.ContractResolver;
            target.NullValueHandling = source.NullValueHandling;
            target.DefaultValueHandling = source.DefaultValueHandling;
            target.ReferenceLoopHandling = source.ReferenceLoopHandling;
            target.DateFormatHandling = source.DateFormatHandling;
            target.DateTimeZoneHandling = source.DateTimeZoneHandling;
            target.DateFormatString = source.DateFormatString;
            target.Formatting = source.Formatting;
            target.MissingMemberHandling = source.MissingMemberHandling;
            target.ObjectCreationHandling = source.ObjectCreationHandling;
            target.PreserveReferencesHandling = source.PreserveReferencesHandling;
            target.TypeNameHandling = source.TypeNameHandling;
            target.MetadataPropertyHandling = source.MetadataPropertyHandling;
            target.FloatFormatHandling = source.FloatFormatHandling;
            target.FloatParseHandling = source.FloatParseHandling;
            target.StringEscapeHandling = source.StringEscapeHandling;
            target.Culture = source.Culture;
            target.MaxDepth = source.MaxDepth;

            foreach (var converter in source.Converters)
            {
                target.Converters.Add(converter);
            }
        }

        private static void CopySystemTextJsonOptions(JsonSerializerOptions source, JsonSerializerOptions target)
        {
            target.PropertyNamingPolicy = source.PropertyNamingPolicy;
            target.WriteIndented = source.WriteIndented;
            target.DefaultIgnoreCondition = source.DefaultIgnoreCondition;
            target.PropertyNameCaseInsensitive = source.PropertyNameCaseInsensitive;
            target.ReadCommentHandling = source.ReadCommentHandling;
            target.AllowTrailingCommas = source.AllowTrailingCommas;
            target.MaxDepth = source.MaxDepth;
            target.NumberHandling = source.NumberHandling;
            target.ReferenceHandler = source.ReferenceHandler;
            target.DefaultBufferSize = source.DefaultBufferSize;
            target.IncludeFields = source.IncludeFields;
            target.IgnoreReadOnlyFields = source.IgnoreReadOnlyFields;
            target.IgnoreReadOnlyProperties = source.IgnoreReadOnlyProperties;
            target.DictionaryKeyPolicy = source.DictionaryKeyPolicy;
            target.Encoder = source.Encoder;

            foreach (var converter in source.Converters)
            {
                target.Converters.Add(converter);
            }
        }

        #endregion
    }
}
