using Microsoft.AspNetCore.Http;

namespace Codi.Core.Diagnostics
{
    public static class ExceptionStackExtension
    {
        public static ExceptionStack AddDetail(this ExceptionStack exceptionStack, ExceptionStatusEnum exceptionStatus, Exception exception)
        {
            ExceptionStackDetail stackDetail = ExceptionStackDetail.Instance(exceptionStatus, exception);
            stackDetail.ParentId = exceptionStack.Id;
            exceptionStack.Details.Add(stackDetail);
            return exceptionStack;
        }

        public static ExceptionStack AddDetail(this ExceptionStack exceptionStack, ExceptionStatusEnum exceptionStatus, Exception exception, Type type)
        {
            ExceptionStackDetail stackDetail = ExceptionStackDetail.Instance(exceptionStatus, exception, type);
            stackDetail.ParentId = exceptionStack.Id;
            exceptionStack.Details.Add(stackDetail);
            return exceptionStack;
        }

        public static ExceptionStack AddDetail(this ExceptionStack exceptionStack, ExceptionStatusEnum exceptionStatus, Type type, string message)
        {
            ExceptionStackDetail stackDetail = ExceptionStackDetail.Instance(exceptionStatus, type, message);
            stackDetail.ParentId = exceptionStack.Id;
            exceptionStack.Details.Add(stackDetail);
            return exceptionStack;
        }


        public static async Task CompleteByContext(this ExceptionStack exceptionStack, HttpContext context)
        {
            ExceptionStackContext request = ExceptionStackContext.Instance(
               context.Request.Method,
               new Uri($"{context.Request.Scheme}://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}").AbsoluteUri
           );

            string payload = await ReadRequestBodyAsync(context.Request);
            if (!string.IsNullOrEmpty(payload))
                request.AddPayload(payload);

            if (context.Request.Headers.Any())
            {
                request.InstanceHeaders();

                foreach (var header in context.Request.Headers)
                    request.AddHeader(header.Key, header.Value);
            }

            request.RemoteIpAddress = context.Connection.RemoteIpAddress?.ToString()!;

            exceptionStack.ContextRequest = request;
            exceptionStack.Origin = context.User?.Claims?.FirstOrDefault(c => c.Type == "scope")?.Value!;

            exceptionStack.Environment = new ExceptionStackServerDetail()
            {
                Hostname = Environment.GetEnvironmentVariable("HOSTNAME")!
            };
        }

        public static ExceptionStackContext AddPayload(this ExceptionStackContext exceptionStackContext, string payload)
        {
            exceptionStackContext.Payload = payload;
            return exceptionStackContext;
        }

        public static ExceptionStackContext AddHeader(this ExceptionStackContext exceptionStackContext, string key, string value)
        {
            exceptionStackContext.Headers.Add(key, value);
            return exceptionStackContext;
        }

        public static ExceptionStackContext InstanceHeaders(this ExceptionStackContext exceptionStackContext)
        {
            exceptionStackContext.Headers = new Dictionary<string, string>();
            return exceptionStackContext;
        }

        /// <summary>
        /// Extrae mensajes unicos de la cadena de innerExceptions y los agrega como details al ExceptionStack.
        /// Descarta mensajes vacios, duplicados exactos, o contenidos en otro mensaje ya visto.
        /// </summary>
        public static ExceptionStack ExtractInnerExceptionDetails(this ExceptionStack exceptionStack, Exception exception)
        {
            var seenMessages = new List<string> { exception.Message };
            var current = exception.InnerException;
            const int maxDepth = 10;
            var depth = 0;

            while (current != null && depth < maxDepth)
            {
                var msg = current.Message;

                bool isRedundant = string.IsNullOrWhiteSpace(msg) ||
                    seenMessages.Any(seen =>
                        string.Equals(seen, msg, StringComparison.OrdinalIgnoreCase) ||
                        seen.Contains(msg, StringComparison.OrdinalIgnoreCase) ||
                        msg.Contains(seen, StringComparison.OrdinalIgnoreCase));

                if (!isRedundant)
                {
                    seenMessages.Add(msg);
                    exceptionStack.AddDetail(ExceptionStatusEnum.Unsolved, current.GetType(), msg);
                }

                current = current.InnerException;
                depth++;
            }

            return exceptionStack;
        }

        private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            if (request.Body == null || !request.Body.CanRead)
                return string.Empty;

            request.EnableBuffering();

            if (request.Body.CanSeek)
                request.Body.Position = 0;

            using var reader = new StreamReader(request.Body, leaveOpen: true);
            var payload = await reader.ReadToEndAsync();

            if (request.Body.CanSeek)
                request.Body.Position = 0;

            return payload;
        }
    }
}
