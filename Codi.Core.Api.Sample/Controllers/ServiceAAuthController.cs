using Codi.Core.Http;
using Microsoft.AspNetCore.Mvc;

namespace Codi.Core.Api.Sample.Controllers
{
    /// <summary>
    /// Simula el Servicio A consumiendo un recurso protegido de Servicio B
    /// usando SendWithAuthAsync con reintentos automaticos.
    ///
    /// Ejemplo de uso real:
    /// 1. PUT /api/service-b/auth/reject-next/1   -> configura 1 rechazo
    /// 2. GET /api/service-a/call-protected-retry  -> ejecuta con reintento automatico
    /// </summary>
    [ApiController]
    [Route("api/service-a")]
    public class ServiceAAuthController : ControllerBase
    {
        private readonly IHttpService _httpService;
        private readonly string _serviceBBaseUrl;

        public ServiceAAuthController(IHttpService httpService, IConfiguration configuration)
        {
            _httpService = httpService;
            _serviceBBaseUrl = configuration["ServiceB:BaseUrl"] ?? "http://localhost:5000";
        }

        /// <summary>
        /// Camino verde: llama al recurso protegido con auth.
        /// El token se obtiene, se agrega al header, y la API responde 200.
        /// </summary>
        [HttpGet("call-protected")]
        public async Task<IActionResult> CallProtected()
        {
            var request = HttpRequestModel.Instance(
                HttpMethodsEnum.Get,
                $"{_serviceBBaseUrl}/api/service-b/auth/protected",
                "ServiceB-Protected");

            var response = await _httpService.SendWithAuthAsync<object, TokenResponse>(
                request,
                authProvider: GetTokenAsync,
                requestEnricher: EnrichWithBearer);

            return Ok(new
            {
                Message = "Llamada exitosa al recurso protegido",
                Data = response.DeserializedResult
            });
        }

        /// <summary>
        /// Escenario de reintentos: llama al endpoint inestable de ServiceB.
        /// Primero configurar rechazos con PUT /api/service-b/auth/reject-next/{count}.
        ///
        /// - reject-next/0 -> exito directo (1 auth + 1 call)
        /// - reject-next/1 -> 1 reintento   (2 auth + 2 calls, default maxAuthRetries=1)
        /// - reject-next/2 -> falla          (maxAuthRetries=1 no alcanza, probar con maxRetries=3)
        /// </summary>
        [HttpGet("call-protected-retry")]
        public async Task<IActionResult> CallProtectedWithRetry([FromQuery] int maxRetries = 1)
        {
            var request = HttpRequestModel.Instance(
                HttpMethodsEnum.Get,
                $"{_serviceBBaseUrl}/api/service-b/auth/protected-unstable",
                "ServiceB-ProtectedUnstable");

            var response = await _httpService.SendWithAuthAsync<object, TokenResponse>(
                request,
                authProvider: GetTokenAsync,
                requestEnricher: EnrichWithBearer,
                maxAuthRetries: maxRetries);

            return Ok(new
            {
                Message = "Llamada exitosa despues de reintentos",
                Data = response.DeserializedResult
            });
        }

        /// <summary>
        /// Auth provider: llama al endpoint de token de ServiceB.
        /// En un MS real, aca iria la logica de cache del token.
        /// </summary>
        private async Task<TokenResponse> GetTokenAsync(bool forceRefresh, CancellationToken cancellationToken)
        {
            var tokenRequest = HttpRequestModel.Instance(
                HttpMethodsEnum.Post,
                $"{_serviceBBaseUrl}/api/service-b/auth/token",
                "ServiceB-Auth");

            var response = await _httpService.SendAsync<TokenResponse>(tokenRequest, cancellationToken: cancellationToken);

            return response.DeserializedResult!;
        }

        /// <summary>
        /// Enricher: agrega el Bearer token al header Authorization del request.
        /// </summary>
        private static void EnrichWithBearer(IHttpRequest request, TokenResponse token)
        {
            request.Headers ??= new Dictionary<string, string>();
            request.Headers["Authorization"] = $"Bearer {token.AccessToken}";
        }
    }

    public class TokenResponse
    {
        public string AccessToken { get; set; } = "";
        public string TokenType { get; set; } = "";
        public int ExpiresIn { get; set; }
    }
}
