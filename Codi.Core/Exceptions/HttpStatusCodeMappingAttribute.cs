using System.Net;

namespace Codi.Core.Exceptions
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class HttpStatusCodeMappingAttribute(HttpStatusCode statusCode) : Attribute
    {
        public HttpStatusCode StatusCode { get; } = statusCode;
    }
}
