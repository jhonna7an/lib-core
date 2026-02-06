using System.Net;
using Codi.Core.Exceptions;
using Codi.Core.Http;
using Codi.Core.Tests.Helpers;

namespace Codi.Core.Tests.Services.Http
{
    public class HttpServiceSendTests
    {
        private readonly MockHttpMessageHandler _handler;
        private readonly HttpService _sut;

        public HttpServiceSendTests()
        {
            _handler = new MockHttpMessageHandler();
            var factory = new MockHttpClientFactory(_handler);
            _sut = new HttpService(factory);
        }

        private static IHttpRequest CreateRequest(string url = "https://api.test.com/resource")
            => HttpRequestModel.Instance(HttpMethodsEnum.Get, url, "TestService");

        #region SendAsync<T>

        [Fact]
        public async Task SendAsync_T_ConRespuesta200_RetornaDeserializado()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"Test","Value":42}""");

            var result = await _sut.SendAsync<TestDto>(CreateRequest());

            Assert.Equal(200, result.StatusCode);
            Assert.NotNull(result.DeserializedResult);
            Assert.Equal("Test", result.DeserializedResult!.Name);
            Assert.Equal(42, result.DeserializedResult.Value);
        }

        [Fact]
        public async Task SendAsync_T_ConRespuesta200_ResultContieneJsonCrudo()
        {
            var json = """{"Name":"Raw","Value":1}""";
            _handler.WithResponse(HttpStatusCode.OK, json);

            var result = await _sut.SendAsync<TestDto>(CreateRequest());

            Assert.Equal(json, result.Result);
        }

        [Fact]
        public async Task SendAsync_T_ConRespuesta200SinBody_DeserializedResultEsNull()
        {
            _handler.WithResponse(HttpStatusCode.OK);

            var result = await _sut.SendAsync<TestDto>(CreateRequest());

            Assert.Equal(200, result.StatusCode);
            Assert.Null(result.DeserializedResult);
            Assert.Null(result.Result);
        }

        [Fact]
        public async Task SendAsync_T_Con401_LanzaUnauthorizedException()
        {
            _handler.WithResponse(HttpStatusCode.Unauthorized, "no autorizado");

            await Assert.ThrowsAsync<UnauthorizedException>(
                () => _sut.SendAsync<TestDto>(CreateRequest()));
        }

        [Fact]
        public async Task SendAsync_T_Con403_LanzaForbiddenException()
        {
            _handler.WithResponse(HttpStatusCode.Forbidden, "prohibido");

            await Assert.ThrowsAsync<ForbiddenException>(
                () => _sut.SendAsync<TestDto>(CreateRequest()));
        }

        [Fact]
        public async Task SendAsync_T_Con503_LanzaServiceUnavailableException()
        {
            _handler.WithResponse(HttpStatusCode.ServiceUnavailable, "servicio no disponible");

            await Assert.ThrowsAsync<ServiceUnavailableException>(
                () => _sut.SendAsync<TestDto>(CreateRequest()));
        }

        [Fact]
        public async Task SendAsync_T_Con500_LanzaUnhandledProcessException()
        {
            _handler.WithResponse(HttpStatusCode.InternalServerError, "error interno");

            await Assert.ThrowsAsync<UnhandledProcessException>(
                () => _sut.SendAsync<TestDto>(CreateRequest()));
        }

        [Fact]
        public async Task SendAsync_T_ConCancellationToken_LanzaOperationCanceled()
        {
            _handler.WithResponse(HttpStatusCode.OK, "{}");
            var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            await Assert.ThrowsAsync<OperationCanceledException>(
                () => _sut.SendAsync<TestDto>(CreateRequest(), cancellationToken: cts.Token));
        }

        [Fact]
        public async Task SendAsync_T_ConSuccessValidator_RespetaValidadorCustom()
        {
            _handler.WithResponse(HttpStatusCode.Created, """{"Name":"Created","Value":1}""");

            var options = new HttpSendOptions
            {
                SuccessStatusCodeValidator = status => status == HttpStatusCode.Created
            };

            var result = await _sut.SendAsync<TestDto>(CreateRequest(), options);

            Assert.Equal(201, result.StatusCode);
            Assert.NotNull(result.DeserializedResult);
        }

        [Fact]
        public async Task SendAsync_T_ConSuccessValidator_FallaConStatusNoEsperado()
        {
            _handler.WithResponse(HttpStatusCode.OK, """{"Name":"OK","Value":1}""");

            var options = new HttpSendOptions
            {
                SuccessStatusCodeValidator = status => status == HttpStatusCode.Created
            };

            await Assert.ThrowsAsync<UnhandledProcessException>(
                () => _sut.SendAsync<TestDto>(CreateRequest(), options));
        }

        #endregion

        #region SendAsync (sin tipo)

        [Fact]
        public async Task SendAsync_ConRespuesta200_NoLanzaExcepcion()
        {
            _handler.WithResponse(HttpStatusCode.OK);

            await _sut.SendAsync(CreateRequest());

            Assert.Single(_handler.SentRequests);
        }

        [Fact]
        public async Task SendAsync_Con500_LanzaUnhandledProcessException()
        {
            _handler.WithResponse(HttpStatusCode.InternalServerError, "error");

            await Assert.ThrowsAsync<UnhandledProcessException>(
                () => _sut.SendAsync(CreateRequest()));
        }

        #endregion

        public class TestDto
        {
            public string Name { get; set; } = "";
            public int Value { get; set; }
        }
    }
}
