using System.Text.Json;

namespace Codi.Core.Json
{
    public class SystemTextJsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerOptions _options;

        public SystemTextJsonSerializer(JsonSerializerOptions? options = null)
        {
            _options = options ?? new JsonSerializerOptions();
        }

        public string Serialize<T>(T value)
            => JsonSerializer.Serialize(value, _options);

        public T? Deserialize<T>(string json)
            => JsonSerializer.Deserialize<T>(json, _options);
    }
}
