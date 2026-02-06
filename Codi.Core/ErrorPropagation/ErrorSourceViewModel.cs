using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Codi.Core.ErrorPropagation
{
    public partial class ErrorSourceViewModel
    {
        [GeneratedRegex(@"^\s+at\s+(?<method>\S+)\(.*?\)\s+in\s+(?<file>.+?):line\s+(?<line>\d+)", RegexOptions.Multiline)]
        private static partial Regex StackFrameRegex();

        [GeneratedRegex(@"^\s+at\s+(?<method>\S+)\(", RegexOptions.Multiline)]
        private static partial Regex StackFrameMethodOnlyRegex();

        [JsonPropertyName("service")]
        public string Service { get; set; }

        [JsonPropertyName("detail")]
        public string Detail { get; set; }

        public static ErrorSourceViewModel Create(string serviceName, Exception exception)
        {
            return new ErrorSourceViewModel
            {
                Service = serviceName,
                Detail = BuildDetail(exception)
            };
        }

        private static string BuildDetail(Exception exception)
        {
            var typeName = exception.GetType().Name;
            var method = FormatMethod(exception);
            var location = FormatLocation(exception.StackTrace);

            if (method is not null && location is not null)
                return $"{typeName} en {method} ({location})";

            if (method is not null)
                return $"{typeName} en {method}";

            return typeName;
        }

        private static string? FormatMethod(Exception exception)
        {
            var site = exception.TargetSite;

            if (site is not null)
            {
                var className = site.DeclaringType?.Name;
                return className is not null ? $"{className}.{site.Name}" : site.Name;
            }

            if (string.IsNullOrEmpty(exception.StackTrace))
                return null;

            var match = StackFrameMethodOnlyRegex().Match(exception.StackTrace);
            if (!match.Success)
                return null;

            var fullMethod = match.Groups["method"].Value;
            var parts = fullMethod.Split('.');
            return parts.Length >= 2
                ? $"{parts[^2]}.{parts[^1]}"
                : fullMethod;
        }

        private static string? FormatLocation(string? stackTrace)
        {
            if (string.IsNullOrEmpty(stackTrace))
                return null;

            var match = StackFrameRegex().Match(stackTrace);
            if (!match.Success)
                return null;

            var fullPath = match.Groups["file"].Value;
            var fileName = Path.GetFileName(fullPath);
            var line = match.Groups["line"].Value;
            return $"{fileName}:{line}";
        }
    }
}
