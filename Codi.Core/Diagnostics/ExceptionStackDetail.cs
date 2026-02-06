using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Codi.Core.Diagnostics
{
    public partial class ExceptionStackDetail
    {
        // Regex compilado para extraer archivo y línea del string Exception.StackTrace
        // Formato: "   at Namespace.Class.Method() in C:\path\file.cs:line 42"
        [GeneratedRegex(@"^\s+at\s+.+?\s+in\s+(?<file>.+?):line\s+(?<line>\d+)", RegexOptions.Multiline)]
        private static partial Regex StackFrameRegex();

        [JsonPropertyName("id")]
        public Guid Id { get; init; }

        [JsonPropertyName("parentId")]
        public Guid ParentId { get; set; }

        [JsonPropertyName("target")]
        public string Target { get; init; }

        [JsonPropertyName("exceptionType")]
        public string ExceptionType { get; init; }

        [JsonPropertyName("exceptionStatus")]
        public string ExceptionStatus { get; init; }

        [JsonPropertyName("fileName")]
        public string FileName { get; init; }

        [JsonPropertyName("lineNumber")]
        public int LineNumber { get; init; }

        [JsonPropertyName("message")]
        public string Message { get; init; }

        [JsonPropertyName("exceptionDate")]
        public string ExceptionDate { get; init; }

        /// <summary>
        /// Extrae FileName y LineNumber del string Exception.StackTrace sin usar new StackTrace().
        /// </summary>
        private static (string? fileName, int lineNumber) ExtractFileInfo(string? stackTrace)
        {
            if (string.IsNullOrEmpty(stackTrace))
                return (null, 0);

            var match = StackFrameRegex().Match(stackTrace);
            if (match.Success)
            {
                return (
                    match.Groups["file"].Value,
                    int.TryParse(match.Groups["line"].Value, out var line) ? line : 0
                );
            }

            return (null, 0);
        }

        internal ExceptionStackDetail(Exception exception)
        {
            var rootEx = exception.GetBaseException();
            var (fileName, lineNumber) = ExtractFileInfo(rootEx.StackTrace);

            Id = Guid.NewGuid();
            ParentId = Guid.Empty;
            Target = rootEx.TargetSite?.DeclaringType?.FullName ?? "unknown";
            ExceptionType = rootEx.GetType().Name;
            ExceptionStatus = ExceptionStatusEnum.Solved.ToString();
            FileName = fileName ?? "unknown";
            LineNumber = lineNumber;
            Message = rootEx.Message;
            ExceptionDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private ExceptionStackDetail(
            ExceptionStatusEnum exceptionStatus,
            Exception exception,
            string? targetOverride = null,
            string? messageOverride = null)
        {
            var rootEx = exception.GetBaseException();
            var (fileName, lineNumber) = ExtractFileInfo(rootEx.StackTrace);

            Id = Guid.NewGuid();
            ParentId = Guid.Empty;
            Target = targetOverride ?? rootEx.TargetSite?.DeclaringType?.FullName ?? "unknown";
            ExceptionType = rootEx.GetType().Name;
            ExceptionStatus = exceptionStatus.ToString();
            FileName = fileName ?? "unknown";
            LineNumber = lineNumber;
            Message = messageOverride ?? rootEx.Message;
            ExceptionDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private ExceptionStackDetail(
            ExceptionStatusEnum exceptionStatus,
            Type type,
            string message)
        {
            var (fileName, lineNumber) = ExtractFileInfo(Environment.StackTrace);

            Id = Guid.NewGuid();
            ParentId = Guid.Empty;
            Target = type.FullName ?? "unknown";
            ExceptionType = type.Name;
            ExceptionStatus = exceptionStatus.ToString();
            FileName = fileName ?? "unknown";
            LineNumber = lineNumber;
            Message = message;
            ExceptionDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static ExceptionStackDetail Instance(
            ExceptionStatusEnum exceptionStatus,
            Exception exception
        ) => new(exceptionStatus, exception);

        public static ExceptionStackDetail Instance(
            ExceptionStatusEnum exceptionStatus,
            Type type,
            string message
        ) => new(exceptionStatus, type, message);

        public static ExceptionStackDetail Instance(
            ExceptionStatusEnum exceptionStatus,
            Exception exception,
            Type type
        ) => new(exceptionStatus, exception, targetOverride: type.FullName);

        public static ExceptionStackDetail Instance(
            ExceptionStatusEnum exceptionStatus,
            Exception exception,
            Type type,
            string message
        ) => new(exceptionStatus, exception, targetOverride: type.FullName, messageOverride: message);
    }
}
