using Codi.Core.Diagnostics;
using System.Net;
using System.Text.Json;

namespace Codi.Core.Http
{
    public class HttpSendOptions
    {
        public string ClientName { get; set; } = "DefaultClient";
        public TimeSpan? Timeout { get; set; }
        public Func<string, string, Task>? PersistenceAction { get; set; }
        public Action<int, string, ExceptionStack>? ExceptionHandlerAction { get; set; }
        public JsonSerializerOptions? JsonSerializerOptions { get; set; }
        public Func<HttpStatusCode, bool>? SuccessStatusCodeValidator { get; set; }
    }
}
