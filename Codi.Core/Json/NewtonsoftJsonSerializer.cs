using Newtonsoft.Json;

namespace Codi.Core.Json
{
    public class NewtonsoftJsonSerializer : IJsonSerializer
    {
        private readonly JsonSerializerSettings _settings;

        public NewtonsoftJsonSerializer(JsonSerializerSettings? settings = null)
        {
            _settings = settings ?? new JsonSerializerSettings();
        }

        public string Serialize<T>(T value)
            => JsonConvert.SerializeObject(value, _settings);

        public T? Deserialize<T>(string json)
            => JsonConvert.DeserializeObject<T>(json, _settings);
    }
}
