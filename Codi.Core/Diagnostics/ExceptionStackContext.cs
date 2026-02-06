using System.Text.Json.Serialization;

namespace Codi.Core.Diagnostics
{
    public class ExceptionStackContext
    {
        [JsonPropertyName("remoteIpAddres")]
        public string RemoteIpAddress { get; set; }

        [JsonPropertyName("httpMethod")]
        public string HttpMethod { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }

        [JsonPropertyName("payload")]
        public string Payload { get; set; }

        [JsonPropertyName("headers")]
        public IDictionary<string, string> Headers { get; set; }

        public ExceptionStackContext(string method, string url)
        {
            HttpMethod = method;
            Url = url;
        }

        public ExceptionStackContext()
        {

        }

        public static ExceptionStackContext Instance(string method, string url)
            => new(method, url);
    }
}
