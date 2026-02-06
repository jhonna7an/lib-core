using System.Text.Json;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public class GlobalExceptionHandlerOptions
    {
        public string TrackingHeaderName { get; set; }
        public string? ServiceName { get; set; }
        public bool EnableCustomizeHttpStatus { get; set; }
        public int? CustomizeErrorHttpStatus { get; set; }
        public JsonSerializerOptions? SerializerOptions { get; set; }
    }
}
