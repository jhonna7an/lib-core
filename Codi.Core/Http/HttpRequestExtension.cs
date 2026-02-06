using System.Text.Json;

namespace Codi.Core.Http
{
    public static class HttpRequestExtension
    {
        public static HttpRequestModel AddPayload(
            this HttpRequestModel request,
            object body,
            HttpContentTypesEnum contentType,
            bool needSerialization = true
        )
        {
            if (contentType == HttpContentTypesEnum.ApplicationJson)
                request.Payload = needSerialization ? JsonSerializer.Serialize(body) : body;

            if (contentType == HttpContentTypesEnum.FormUrlencoded)
                request.Payload = body;

            request.ContentType = contentType;
            return request;
        }

        public static HttpRequestModel AddPayload(
            this HttpRequestModel request,
            object body,
            HttpContentTypesEnum contentType,
            JsonSerializerOptions options
        )
        {
            if (contentType == HttpContentTypesEnum.ApplicationJson)
                request.Payload = JsonSerializer.Serialize(body, options);

            if (contentType == HttpContentTypesEnum.FormUrlencoded)
                request.Payload = body;

            request.ContentType = contentType;
            return request;
        }

        public static HttpRequestModel AddHeader(this HttpRequestModel request, string key, string value)
        {
            request.Headers.Add(key, value);
            return request;
        }

        //public static ServiceLogRequestEntity CompleteByHttpRequest(
        //    this ServiceLogRequestEntity serviceLogRequestEntity,
        //    IHttpRequest httpRequest
        //)
        //{

        //    serviceLogRequestEntity.Method = httpRequest.HttpMethod.ToString();
        //    serviceLogRequestEntity.Payload = httpRequest.Payload;
        //    return serviceLogRequestEntity;
        //}
    }
}
