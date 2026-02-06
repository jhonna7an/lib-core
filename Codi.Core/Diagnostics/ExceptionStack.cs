using System.Text.Json.Serialization;
using Codi.Core.ErrorPropagation;

namespace Codi.Core.Diagnostics
{
    public class ExceptionStack
    {
        /// <summary>
        /// Source original del microservicio que origino el error.
        /// Se preserva durante la propagacion entre servicios para mantener la trazabilidad.
        /// </summary>
        [JsonIgnore]
        public ErrorSourceViewModel? OriginalSource { get; set; }

        [JsonPropertyName("id")]
        public Guid Id { get; set; }

        [JsonPropertyName("externalTraceId")]
        public string ExternalTraceId { get; set; }

        [JsonPropertyName("origin")]
        public string Origin { get; set; }

        [JsonPropertyName("environment")]
        public ExceptionStackServerDetail Environment { get; set; }

        [JsonPropertyName("contextRequest")]
        public ExceptionStackContext ContextRequest { get; set; }

        [JsonPropertyName("details")]
        public List<ExceptionStackDetail> Details { get; set; }

        internal ExceptionStack()
        {
            Id = Guid.NewGuid();
            Details = new List<ExceptionStackDetail>();
        }

        private ExceptionStack(string reasonCode)
        {
            Id = !string.IsNullOrEmpty(reasonCode) && Guid.TryParse(reasonCode, out Guid resultGuid) ? resultGuid : Guid.NewGuid();
            Details = new List<ExceptionStackDetail>();
        }

        public static ExceptionStack Instance()
            => new();

        public static ExceptionStack Instance(string reasonCode)
            => new(reasonCode);

        public override string ToString()
        {
            var firstDetail = Details.FirstOrDefault();
            if (firstDetail is null)
                return $"[{Id}]";

            var location = firstDetail.FileName != "unknown" && firstDetail.LineNumber > 0
                ? $" ({firstDetail.FileName}:{firstDetail.LineNumber})"
                : string.Empty;

            var message = !string.IsNullOrEmpty(firstDetail.Message)
                ? $" - {Truncate(firstDetail.Message, 80)}"
                : string.Empty;

            return $"[{Id}] {firstDetail.ExceptionType} en {firstDetail.Target}{location}{message}";
        }

        private static string Truncate(string value, int maxLength)
            => value.Length <= maxLength ? value : $"{value[..maxLength]}...";
    }
}
