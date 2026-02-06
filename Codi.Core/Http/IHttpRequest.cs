using Codi.Core.Http;

namespace Codi.Core.Http
{
    public interface IHttpRequest
    {
        public string Service { get; set; }
        public HttpMethodsEnum HttpMethod { get; set; }
        public string Url { get; set; }
        public object Payload { get; set; }
        public HttpContentTypesEnum ContentType { get; set; }
        public Dictionary<string, string> Headers { get; set; }
    }
}
