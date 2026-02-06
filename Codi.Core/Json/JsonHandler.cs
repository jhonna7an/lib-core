namespace Codi.Core.Json
{
    public static class JsonHandler
    {
        private static IJsonSerializer? _serializer;

        public static string Serialize<T>(T value)
            => GetSerializer().Serialize(value);

        public static T? Deserialize<T>(string json)
            => GetSerializer().Deserialize<T>(json);

        public static void Configure(IJsonSerializer serializer)
        {
            ArgumentNullException.ThrowIfNull(serializer);
            _serializer = serializer;
        }

        public static bool IsConfigured => _serializer is not null;

        /// <summary>
        /// Solo para testing - resetea el serializer.
        /// </summary>
        internal static void Reset() => _serializer = null;

        private static IJsonSerializer GetSerializer()
            => _serializer ?? throw new InvalidOperationException(
                "JsonHandler no esta configurado. " +
                "Llama a 'services.UseSystemTextJson()' o 'services.UseNewtonsoftJson()' en Program.cs");
    }
}
