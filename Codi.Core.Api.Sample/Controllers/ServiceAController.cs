using Codi.Core.Http;
using Microsoft.AspNetCore.Mvc;

namespace Codi.Core.Api.Sample.Controllers
{
    /// <summary>
    /// Simula el Servicio A - Llama al Servicio B
    /// Si B falla, el error se propaga y el GlobalExceptionHandler de A lo maneja
    /// </summary>
    [ApiController]
    [Route("api/service-a")]
    public class ServiceAController : ControllerBase
    {
        private readonly IHttpService _httpService;
        private readonly string _serviceBBaseUrl;

        public ServiceAController(IHttpService httpService, IConfiguration configuration)
        {
            _httpService = httpService;
            _serviceBBaseUrl = configuration["ServiceB:BaseUrl"] ?? "http://localhost:5000";
        }

        [HttpGet("call-not-found")]
        public async Task<IActionResult> CallNotFound()
        {
            return await CallServiceB("not-found");
        }

        [HttpGet("call-bad-request")]
        public async Task<IActionResult> CallBadRequest()
        {
            return await CallServiceB("bad-request");
        }

        [HttpGet("call-unauthorized")]
        public async Task<IActionResult> CallUnauthorized()
        {
            return await CallServiceB("unauthorized");
        }

        [HttpGet("call-forbidden")]
        public async Task<IActionResult> CallForbidden()
        {
            return await CallServiceB("forbidden");
        }

        [HttpGet("call-conflict")]
        public async Task<IActionResult> CallConflict()
        {
            return await CallServiceB("conflict");
        }

        [HttpGet("call-timeout")]
        public async Task<IActionResult> CallTimeout()
        {
            return await CallServiceB("timeout");
        }

        [HttpGet("call-custom/{statusCode}")]
        public async Task<IActionResult> CallCustom(int statusCode)
        {
            return await CallServiceB($"custom/{statusCode}");
        }

        [HttpGet("call-success")]
        public async Task<IActionResult> CallSuccess()
        {
            return await CallServiceB("success");
        }

        [HttpGet("call-inner-exception/db-error")]
        public async Task<IActionResult> CallInnerExceptionDbError()
        {
            return await CallServiceB("inner-exception/db-error");
        }

        [HttpGet("call-inner-exception/json-error")]
        public async Task<IActionResult> CallInnerExceptionJsonError()
        {
            return await CallServiceB("inner-exception/json-error");
        }

        [HttpGet("call-inner-exception/http-error")]
        public async Task<IActionResult> CallInnerExceptionHttpError()
        {
            return await CallServiceB("inner-exception/http-error");
        }

        [HttpGet("call-inner-exception/redundant-messages")]
        public async Task<IActionResult> CallInnerExceptionRedundant()
        {
            return await CallServiceB("inner-exception/redundant-messages");
        }

        [HttpGet("call-inner-exception/sp-error")]
        public async Task<IActionResult> CallInnerExceptionSpError()
        {
            return await CallServiceB("inner-exception/sp-error");
        }

        [HttpGet("call-inner-exception/propagated")]
        public async Task<IActionResult> CallInnerExceptionPropagated()
        {
            return await CallServiceB("inner-exception/propagated");
        }

        private async Task<IActionResult> CallServiceB(string endpoint)
        {
            var request = HttpRequestModel.Instance(
                HttpMethodsEnum.Get,
                $"{_serviceBBaseUrl}/api/service-b/{endpoint}",
                "ServiceB"
            );

            // Sin try-catch - si falla, el GlobalExceptionHandler lo maneja
            var response = await _httpService.SendAsync<object>(request);

            return Ok(new
            {
                Message = "Llamada exitosa a Service B",
                Data = response.DeserializedResult
            });
        }
    }
}
