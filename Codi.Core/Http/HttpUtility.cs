using Codi.Core.Http;

namespace Codi.Core.Http
{
    public static class HttpUtility
    {
        public static HttpMethod GetMethod(HttpMethodsEnum method)
        {
            return method switch
            {
                HttpMethodsEnum.Get => HttpMethod.Get,
                HttpMethodsEnum.Post => HttpMethod.Post,
                HttpMethodsEnum.Put => HttpMethod.Put,
                HttpMethodsEnum.Delete => HttpMethod.Delete,
                HttpMethodsEnum.Patch => HttpMethod.Patch,
                HttpMethodsEnum.Head => HttpMethod.Head
            };
        }
    }
}
