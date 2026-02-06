using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;

namespace Codi.Core.Http
{
    public class HttpService(IHttpClientFactory httpClientFactory) : IHttpService
    {
        public async Task<IHttpResponse<T>> SendAsync<T>(
            IHttpRequest request,
            HttpSendOptions? options = null,
            CancellationToken cancellationToken = default
        ) where T : class
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var client = CreateClient(options);
                using var httpRequestMessage = BuildRequestMessage(request);

                using var response = await client.SendAsync(httpRequestMessage, cancellationToken);

                await HandlePersistenceAsync(response, options);

                await response.ValidateResponseAsync(request.Service, options?.ExceptionHandlerAction, options?.SuccessStatusCodeValidator);

                return await HttpResponseModel<T>.InstanceAsync(response, options?.JsonSerializerOptions);
            }
            catch (Exception ex) when (IsHttpException(ex))
            {
                throw CreateHttpException(ex, request.Service);
            }
        }

        public async Task SendAsync(
            IHttpRequest request,
            HttpSendOptions? options = null,
            CancellationToken cancellationToken = default
        )
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                var client = CreateClient(options);
                using var httpRequestMessage = BuildRequestMessage(request);

                using var response = await client.SendAsync(httpRequestMessage, cancellationToken);

                await response.ValidateResponseAsync(request.Service, options?.ExceptionHandlerAction, options?.SuccessStatusCodeValidator);
            }
            catch (Exception ex) when (IsHttpException(ex))
            {
                throw CreateHttpException(ex, request.Service);
            }
        }

        public Task<IHttpResponse<T>> SendWithAuthAsync<T, TAuth>(
            IHttpRequest request,
            Func<bool, CancellationToken, Task<TAuth>> authProvider,
            Action<IHttpRequest, TAuth> requestEnricher,
            HttpSendOptions? options = null,
            int maxAuthRetries = 1,
            CancellationToken cancellationToken = default
        ) where T : class
        {
            var originalHeaders = request.Headers is not null
                ? new Dictionary<string, string>(request.Headers)
                : [];

            return SendWithAuthInternalAsync<T, TAuth>(
                request, 
                authProvider, 
                requestEnricher, 
                options,
                originalHeaders, 
                maxAuthRetries, 
                attempt: 0, 
                cancellationToken
            );
        }

        private async Task<IHttpResponse<T>> SendWithAuthInternalAsync<T, TAuth>(
            IHttpRequest request,
            Func<bool, CancellationToken, Task<TAuth>> authProvider,
            Action<IHttpRequest, TAuth> requestEnricher,
            HttpSendOptions? options,
            Dictionary<string, string> originalHeaders,
            int maxAuthRetries,
            int attempt,
            CancellationToken cancellationToken
        ) where T : class
        {
            cancellationToken.ThrowIfCancellationRequested();

            bool forceRefresh = attempt > 0;

            if (forceRefresh)
                request.Headers = new Dictionary<string, string>(originalHeaders);

            var auth = await authProvider(forceRefresh, cancellationToken);
            requestEnricher(request, auth);

            try
            {
                return await SendAsync<T>(request, options, cancellationToken);
            }
            catch (Exception ex) when (attempt < maxAuthRetries && ex is UnauthorizedException or ForbiddenException)
            {
                return await SendWithAuthInternalAsync<T, TAuth>(
                    request, authProvider, requestEnricher, options,
                    originalHeaders, maxAuthRetries, attempt + 1, cancellationToken);
            }
        }

        private HttpClient CreateClient(HttpSendOptions? options)
        {
            options ??= new HttpSendOptions();
            var client = httpClientFactory.CreateClient(options.ClientName);

            if (options.Timeout.HasValue)
                client.Timeout = options.Timeout.Value;

            return client;
        }

        private static HttpRequestMessage BuildRequestMessage(IHttpRequest request)
        {
            var httpMethod = HttpUtility.GetMethod(request.HttpMethod);
            var httpRequestMessage = new HttpRequestMessage(httpMethod, request.Url);

            if (request.Payload is not null)
                httpRequestMessage.AddPayload(request.Payload, request.ContentType);

            if (request.Headers is not null && request.Headers.Any())
                request.Headers.ForEach(header => httpRequestMessage.AddHeader(header.Key, header.Value));

            return httpRequestMessage;
        }

        private static async Task HandlePersistenceAsync(HttpResponseMessage response, HttpSendOptions? options)
        {
            if (options?.PersistenceAction is null)
                return;

            var content = await response.ReadContentAsync();
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfffffff");

            await options.PersistenceAction(content, timestamp);
        }

        private static bool IsHttpException(Exception ex) =>
            ex is ArgumentNullException or
            InvalidOperationException or
            HttpRequestException or
            AggregateException;

        private static HttpException CreateHttpException(Exception ex, string service) =>
            HttpException.Instance("Ocurrió un error inesperado en la petición enviada, para mas información vea el detalle técnico")
                .HandleInnerException(ex)
                .AddExceptionStackDetail($"Ocurrió un error en la integración de {service}", ExceptionStatusEnum.Solved);
    }
}
