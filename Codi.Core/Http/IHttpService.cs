using Codi.Core.Http;

namespace Codi.Core.Http
{
    public interface IHttpService
    {
        Task<IHttpResponse<T>> SendAsync<T>(
            IHttpRequest request,
            HttpSendOptions? options = null,
            CancellationToken cancellationToken = default
        ) where T : class;

        Task SendAsync(
            IHttpRequest request,
            HttpSendOptions? options = null,
            CancellationToken cancellationToken = default
        );

        Task<IHttpResponse<T>> SendWithAuthAsync<T, TAuth>(
            IHttpRequest request,
            Func<bool, CancellationToken, Task<TAuth>> authProvider,
            Action<IHttpRequest, TAuth> requestEnricher,
            HttpSendOptions? options = null,
            int maxAuthRetries = 1,
            CancellationToken cancellationToken = default
        ) where T : class;
    }
}
