using System.Net;
using Codi.Core.Exceptions;
using Codi.Core.Http;
using Codi.Core.Tests.Helpers;

namespace Codi.Core.Tests.Services.Http
{
    public class HttpServiceSendWithAuthTests
    {
        private readonly MockHttpMessageHandler _handler;
        private readonly HttpService _sut;

        public HttpServiceSendWithAuthTests()
        {
            _handler = new MockHttpMessageHandler();
            var factory = new MockHttpClientFactory(_handler);
            _sut = new HttpService(factory);
        }

        private static IHttpRequest CreateRequest(string url = "https://api.test.com/resource")
            => HttpRequestModel.Instance(HttpMethodsEnum.Get, url, "TestService");

        private static Func<bool, CancellationToken, Task<TokenResponse>> CreateAuthProvider(
            List<(bool forceRefresh, int callOrder)>? tracker = null)
        {
            int callCount = 0;
            return (forceRefresh, ct) =>
            {
                callCount++;
                tracker?.Add((forceRefresh, callCount));
                return Task.FromResult(new TokenResponse { AccessToken = $"token-{callCount}" });
            };
        }

        private static Action<IHttpRequest, TokenResponse> CreateRequestEnricher(
            List<string>? tokenTracker = null)
        {
            return (req, token) =>
            {
                tokenTracker?.Add(token.AccessToken);
                req.Headers ??= new Dictionary<string, string>();
                req.Headers["Authorization"] = $"Bearer {token.AccessToken}";
            };
        }

        #region Camino verde - autenticación exitosa

        [Fact]
        public async Task SendWithAuthAsync_ConApiExitosa_RetornaRespuestaDeserialized()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var result = await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(),
                CreateRequestEnricher());

            Assert.Equal(200, result.StatusCode);
            Assert.NotNull(result.DeserializedResult);
            Assert.Equal("OK", result.DeserializedResult!.Name);
        }

        [Fact]
        public async Task SendWithAuthAsync_ConApiExitosa_LlamaAuthProviderUnaVez()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");
            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(authCalls),
                CreateRequestEnricher());

            Assert.Single(authCalls);
            Assert.False(authCalls[0].forceRefresh);
        }

        [Fact]
        public async Task SendWithAuthAsync_ConApiExitosa_AgregaHeaderDeAuth()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");
            var tokens = new List<string>();

            await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(),
                CreateRequestEnricher(tokens));

            Assert.Single(tokens);
            Assert.Equal("token-1", tokens[0]);

            var sentRequest = _handler.SentRequests[0];
            Assert.True(sentRequest.Headers.Contains("Authorization"));
            Assert.Equal("Bearer token-1", sentRequest.Headers.GetValues("Authorization").First());
        }

        #endregion

        #region Reintentos por 401

        [Fact]
        public async Task SendWithAuthAsync_Con401YReintento_RefrescaTokenYReintenta()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "no autorizado")
                .WithResponse(HttpStatusCode.OK, """{"Name":"Retry","Value":2}""");

            var authCalls = new List<(bool forceRefresh, int callOrder)>();
            var tokens = new List<string>();

            var result = await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(authCalls),
                CreateRequestEnricher(tokens));

            Assert.Equal(200, result.StatusCode);
            Assert.Equal("Retry", result.DeserializedResult!.Name);

            Assert.Equal(2, authCalls.Count);
            Assert.False(authCalls[0].forceRefresh);
            Assert.True(authCalls[1].forceRefresh);

            Assert.Equal(2, tokens.Count);
            Assert.Equal("token-1", tokens[0]);
            Assert.Equal("token-2", tokens[1]);
        }

        [Fact]
        public async Task SendWithAuthAsync_Con401YMaxRetriesAgotados_LanzaUnauthorizedException()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "intento 1")
                .WithResponse(HttpStatusCode.Unauthorized, "intento 2");

            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await Assert.ThrowsAsync<UnauthorizedException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(authCalls),
                    CreateRequestEnricher(),
                    maxAuthRetries: 1));

            Assert.Equal(2, authCalls.Count);
        }

        #endregion

        #region Reintentos por 403

        [Fact]
        public async Task SendWithAuthAsync_Con403YReintento_RefrescaTokenYReintenta()
        {
            _handler
                .WithResponse(HttpStatusCode.Forbidden, "prohibido")
                .WithResponse(HttpStatusCode.OK, """{"Name":"ForbiddenRetry","Value":3}""");

            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            var result = await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(authCalls),
                CreateRequestEnricher());

            Assert.Equal(200, result.StatusCode);
            Assert.Equal("ForbiddenRetry", result.DeserializedResult!.Name);

            Assert.Equal(2, authCalls.Count);
            Assert.True(authCalls[1].forceRefresh);
        }

        [Fact]
        public async Task SendWithAuthAsync_Con403YMaxRetriesAgotados_LanzaForbiddenException()
        {
            _handler
                .WithResponse(HttpStatusCode.Forbidden, "intento 1")
                .WithResponse(HttpStatusCode.Forbidden, "intento 2");

            await Assert.ThrowsAsync<ForbiddenException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(),
                    CreateRequestEnricher(),
                    maxAuthRetries: 1));
        }

        #endregion

        #region maxAuthRetries configurable

        [Fact]
        public async Task SendWithAuthAsync_ConMaxRetries0_NoReintentaEn401()
        {
            _handler.WithResponse(HttpStatusCode.Unauthorized, "no autorizado");
            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await Assert.ThrowsAsync<UnauthorizedException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(authCalls),
                    CreateRequestEnricher(),
                    maxAuthRetries: 0));

            Assert.Single(authCalls);
        }

        [Fact]
        public async Task SendWithAuthAsync_ConMaxRetries3_ReintentaHasta3Veces()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "intento 1")
                .WithResponse(HttpStatusCode.Unauthorized, "intento 2")
                .WithResponse(HttpStatusCode.Unauthorized, "intento 3")
                .WithResponse(HttpStatusCode.OK, """{"Name":"Finally","Value":4}""");

            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            var result = await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(authCalls),
                CreateRequestEnricher(),
                maxAuthRetries: 3);

            Assert.Equal(200, result.StatusCode);
            Assert.Equal(4, authCalls.Count);
            Assert.False(authCalls[0].forceRefresh);
            Assert.True(authCalls[1].forceRefresh);
            Assert.True(authCalls[2].forceRefresh);
            Assert.True(authCalls[3].forceRefresh);
        }

        [Fact]
        public async Task SendWithAuthAsync_ConMaxRetries3YTodosFallan_LanzaExcepcionDespuesDe4Intentos()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "1")
                .WithResponse(HttpStatusCode.Unauthorized, "2")
                .WithResponse(HttpStatusCode.Unauthorized, "3")
                .WithResponse(HttpStatusCode.Unauthorized, "4");

            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await Assert.ThrowsAsync<UnauthorizedException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(authCalls),
                    CreateRequestEnricher(),
                    maxAuthRetries: 3));

            Assert.Equal(4, authCalls.Count);
        }

        #endregion

        #region Restauración de headers

        [Fact]
        public async Task SendWithAuthAsync_EnReintento_RestauraHeadersOriginales()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "no autorizado")
                .WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var request = CreateRequest();
            request.Headers = new Dictionary<string, string>
            {
                ["X-Custom"] = "original-value",
                ["X-Tracking"] = "trace-123"
            };

            var tokens = new List<string>();

            await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                request,
                CreateAuthProvider(),
                CreateRequestEnricher(tokens));

            // Verifica que el segundo request tiene los headers originales + nuevo token
            var secondRequest = _handler.SentRequests[1];
            Assert.True(secondRequest.Headers.Contains("X-Custom"));
            Assert.True(secondRequest.Headers.Contains("X-Tracking"));
            Assert.True(secondRequest.Headers.Contains("Authorization"));
            Assert.Equal("Bearer token-2", secondRequest.Headers.GetValues("Authorization").First());
        }

        [Fact]
        public async Task SendWithAuthAsync_SinHeadersIniciales_FuncionaCorrectamente()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "no autorizado")
                .WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var request = CreateRequest();
            request.Headers = null!;

            await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                request,
                CreateAuthProvider(),
                CreateRequestEnricher());

            Assert.Equal(2, _handler.SentRequests.Count);
        }

        #endregion

        #region Errores no-auth no reintentan

        [Fact]
        public async Task SendWithAuthAsync_Con500_NoReintentaYLanzaExcepcion()
        {
            _handler.WithResponse(HttpStatusCode.InternalServerError, "error interno");
            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await Assert.ThrowsAsync<UnhandledProcessException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(authCalls),
                    CreateRequestEnricher()));

            Assert.Single(authCalls);
            Assert.Single(_handler.SentRequests);
        }

        [Fact]
        public async Task SendWithAuthAsync_Con503_NoReintentaYLanzaServiceUnavailable()
        {
            _handler.WithResponse(HttpStatusCode.ServiceUnavailable, "no disponible");
            var authCalls = new List<(bool forceRefresh, int callOrder)>();

            await Assert.ThrowsAsync<ServiceUnavailableException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(authCalls),
                    CreateRequestEnricher()));

            Assert.Single(authCalls);
        }

        #endregion

        #region CancellationToken

        [Fact]
        public async Task SendWithAuthAsync_ConCancellationToken_LanzaOperationCanceled()
        {
            _handler.WithResponse(HttpStatusCode.OK, "{}");
            var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            await Assert.ThrowsAsync<OperationCanceledException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    CreateAuthProvider(),
                    CreateRequestEnricher(),
                    cancellationToken: cts.Token));
        }

        [Fact]
        public async Task SendWithAuthAsync_CancelacionDuranteReintento_DetieneRecursion()
        {
            _handler
                .WithResponse(HttpStatusCode.Unauthorized, "no autorizado")
                .WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var cts = new CancellationTokenSource();
            int authCallCount = 0;

            Func<bool, CancellationToken, Task<TokenResponse>> authProvider = async (forceRefresh, ct) =>
            {
                authCallCount++;
                if (authCallCount == 2)
                    await cts.CancelAsync();

                ct.ThrowIfCancellationRequested();
                return new TokenResponse { AccessToken = $"token-{authCallCount}" };
            };

            await Assert.ThrowsAsync<OperationCanceledException>(
                () => _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                    CreateRequest(),
                    authProvider,
                    CreateRequestEnricher(),
                    cancellationToken: cts.Token));
        }

        #endregion

        #region HttpSendOptions se propaga

        [Fact]
        public async Task SendWithAuthAsync_ConOptions_PropagaOptionsAlSend()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var options = new HttpSendOptions
            {
                Timeout = TimeSpan.FromSeconds(5),
                SuccessStatusCodeValidator = status => status == HttpStatusCode.OK
            };

            var result = await _sut.SendWithAuthAsync<TestDto, TokenResponse>(
                CreateRequest(),
                CreateAuthProvider(),
                CreateRequestEnricher(),
                options);

            Assert.Equal(200, result.StatusCode);
        }

        #endregion

        #region Modelos de test

        public class TestDto
        {
            public string Name { get; set; } = "";
            public int Value { get; set; }
        }

        public class TokenResponse
        {
            public string AccessToken { get; set; } = "";
        }

        #endregion
    }
}
