using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;
using System.Net;
using System.Text.Json;

namespace Codi.Core.Http
{
    public static class HttpResponseMessageExtension
    {
        public static async Task<string> ReadContentAsync(this HttpResponseMessage response)
            => await response.Content.ReadAsStringAsync();

        public static bool IsSuccessStatusCode(this HttpResponseMessage response)
            => response.StatusCode == HttpStatusCode.Accepted;

        public static bool IsAuthorizationError(this HttpResponseMessage response)
            => response?.StatusCode == HttpStatusCode.Unauthorized || response?.StatusCode == HttpStatusCode.Forbidden;

        public static async Task ValidateResponseAsync(
            this HttpResponseMessage response,
            string service,
            Action<int, string, ExceptionStack>? integrationExceptionHandlerAction = null,
            Func<HttpStatusCode, bool>? successStatusCodeValidator = null
        )
        {
            var statusCode = response.StatusCode;

            // 202 = error estandar de nuestros microservicios
            if (statusCode == HttpStatusCode.Accepted)
            {
                string content = await response.Content.ReadAsStringAsync();
                HandleIntegrationException(content);
            }

            // Validar exito: usa el validator custom si existe, sino acepta cualquier 2xx
            bool isSuccess = successStatusCodeValidator?.Invoke(statusCode) ?? response.IsSuccessStatusCode;

            if (isSuccess)
                return;

            // 4xx / 5xx = error externo
            string errorContent = await response.Content.ReadAsStringAsync();

            if (statusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                HandleAuthorizationException(statusCode, errorContent);

            HandleDefaultException(statusCode, errorContent, integrationExceptionHandlerAction);
        }

        private static void HandleIntegrationException(string content)
        {
            var errorPropagation = DeserializeContent<ErrorPropagationViewModel>(content);
            var exceptionStack = ExceptionStack.Instance(errorPropagation.ReasonCode);
            exceptionStack.OriginalSource = errorPropagation.Source;

            var exception = ExceptionFactory.Create(
                errorPropagation.StatusCode,
                errorPropagation.Message,
                errorPropagation.Errors,
                exceptionStack);

            throw (Exception)exception.AddExceptionStackDetails(ExceptionStatusEnum.Unsolved, errorPropagation.Errors);
        }

        private static void HandleAuthorizationException(HttpStatusCode statusCode, string content)
        {
            if (statusCode == HttpStatusCode.Unauthorized)
                throw UnauthorizedException.Instance(content);

            if (statusCode == HttpStatusCode.Forbidden)
                throw ForbiddenException.Instance(content);
        }

        private static void HandleDefaultException(
            HttpStatusCode statusCode,
            string content,
            Action<int, string, ExceptionStack>? integrationExceptionHandlerAction = null
        )
        {
            if (statusCode == HttpStatusCode.ServiceUnavailable)
            {
                throw ServiceUnavailableException.Instance(content)
                    .CompleteStack(ExceptionStatusEnum.Unsolved, typeof(ServiceUnavailableException));
            }

            if (integrationExceptionHandlerAction is not null)
            {
                integrationExceptionHandlerAction((int)statusCode, content, ExceptionStack.Instance());
                return;
            }

            throw UnhandledProcessException.Instance()
                .AddExceptionStackDetail(content, ExceptionStatusEnum.Unsolved);
        }

        private static T DeserializeContent<T>(string content) where T : class
        {
            try
            {
                return JsonSerializer.Deserialize<T>(content)!;
            }
            catch (Exception ex)
            {
                throw JsonSerializationException.Instance("Ocurrio un error al intentar deserializar la respuesta")
                    .AddExceptionStackDetail(ex.Message, ExceptionStatusEnum.Unsolved);
            }
        }
    }
}
