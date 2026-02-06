using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;
using System.Globalization;
using System.Text.Json;

namespace Codi.Core.Configuration
{
    public class EnvironmentService : IEnvironmentService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;

        public EnvironmentService(IWebHostEnvironment hostingEnvironment, IConfiguration configuration)
        {
            _webHostEnvironment = hostingEnvironment;
            _configuration = configuration;
        }

        public string GetByKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return null!;

            return _webHostEnvironment.IsProduction()
                    ? Environment.GetEnvironmentVariable(key)!
                    : key;
        }

        public string GetByKeyFull(string key)
        {
            if (string.IsNullOrEmpty(key))
                throw InvalidPreconditionValueException.Instance($"No se pudo encontrar el valor de la variable de entorno")
                    .AddExceptionStackDetail($"El valor de la key es inválido: {key}", ExceptionStatusEnum.Solved);

            string configValue = _configuration[key];

            var environmentVariableValue = _webHostEnvironment.IsProduction()
                ? Environment.GetEnvironmentVariable(configValue)!
                : configValue!;

            if (string.IsNullOrEmpty(environmentVariableValue))
                throw InvalidEnvironmentVariableException.Instance(key);

            return environmentVariableValue;
        }

        public T GetByKeyFull<T>(string key)
        {
            string raw = GetByKeyFull(key);

            try
            {
                return (T)Convert.ChangeType(raw, typeof(T), CultureInfo.InvariantCulture)!;
            }
            catch
            {
                throw InvalidEnvironmentVariableException.Instance(key)
                    .AddExceptionStackDetail($"El valor de la variable de entorno «{key}» es inválido", ExceptionStatusEnum.Solved);
            }
        }

        public T GetJsonByKey<T>(string key) where T : class
        {
            string raw = GetByKeyFull(key);

            try
            {
                return JsonSerializer.Deserialize<T>(raw)
                    ?? throw new JsonException("Deserializacion retorno null");
            }
            catch (JsonException ex)
            {
                throw InvalidEnvironmentVariableException.Instance(key)
                    .AddExceptionStackDetail($"El valor de la variable de entorno «{key}» no es un JSON valido: {ex.Message}", ExceptionStatusEnum.Solved);
            }
        }

        public string GetUrlByKey(string key)
        {
            string url = GetByKeyFull(key);
            return url.TrimEnd('/');
        }

        public string GetUrlByKey(string key, string path)
        {
            string baseUrl = GetUrlByKey(key);
            string normalizedPath = path.TrimStart('/');
            return $"{baseUrl}/{normalizedPath}";
        }
    }
}
