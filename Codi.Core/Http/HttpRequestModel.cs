using Codi.Core.Http;

namespace Codi.Core.Http
{
    public class HttpRequestModel : IHttpRequest
    {
        public string Service { get; set; }
        public HttpMethodsEnum HttpMethod { get; set; }
        public string Url { get; set; }
        public object Payload { get; set; }
        public HttpContentTypesEnum ContentType { get; set; }
        public Dictionary<string, string> Headers { get; set; }

        private HttpRequestModel(HttpMethodsEnum method, string url, string service)
        {
            Service = service;
            HttpMethod = method;
            Url = url;
            Headers = new Dictionary<string, string>();
        }

        public static HttpRequestModel Instance(HttpMethodsEnum method, string url, string service)
            => new(method, url, service);
    }
}
