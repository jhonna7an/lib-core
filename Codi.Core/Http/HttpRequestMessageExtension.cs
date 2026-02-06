using Codi.Core.Http;
using System.Text;

namespace Codi.Core.Http
{
    public static class HttpRequestMessageExtension
    {
        public static HttpRequestMessage AddPayload(
            this HttpRequestMessage request,
            object payload,
            HttpContentTypesEnum contentType
        )
        {
            if (contentType == HttpContentTypesEnum.ApplicationJson)
                request.Content = new StringContent((string)payload, Encoding.UTF8, "application/json");

            if (contentType == HttpContentTypesEnum.FormUrlencoded)
                request.Content = new FormUrlEncodedContent((IDictionary<string, string>)payload);

            return request;
        }

        public static HttpRequestMessage AddHeader(
           this HttpRequestMessage request,
           string key,
           string value
        )
        {
            request.Headers.Add(key, value);
            return request;
        }
    }
}
