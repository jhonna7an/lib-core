using Microsoft.AspNetCore.Mvc;

namespace Codi.Core.Api.Sample.Controllers
{
    /// <summary>
    /// Simula una API externa que requiere autenticacion OAuth2 client credentials.
    /// Emite tokens y valida requests con Bearer token.
    /// </summary>
    [ApiController]
    [Route("api/service-b/auth")]
    public class ServiceBAuthController : ControllerBase
    {
        // Contador estatico para simular token expirado en el primer intento
        private static int _protectedCallCount;
        private static int _rejectNextCalls;

        /// <summary>
        /// Simula un endpoint OAuth2 /token que devuelve un access_token.
        /// </summary>
        [HttpPost("token")]
        public IActionResult GetToken()
        {
            var token = Guid.NewGuid().ToString("N");

            return Ok(new
            {
                AccessToken = token,
                TokenType = "Bearer",
                ExpiresIn = 3600
            });
        }

        /// <summary>
        /// Recurso protegido - requiere header Authorization: Bearer {token}.
        /// Retorna 200 si el token es valido.
        /// </summary>
        [HttpGet("protected")]
        public IActionResult GetProtectedResource()
        {
            if (!Request.Headers.TryGetValue("Authorization", out var authHeader)
                || !authHeader.ToString().StartsWith("Bearer "))
            {
                return Unauthorized(new { Error = "Token no proporcionado" });
            }

            return Ok(new
            {
                Message = "Acceso concedido al recurso protegido",
                Timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Recurso protegido que rechaza las primeras N llamadas con 401 (simula token expirado).
        /// Usar PUT /api/service-b/auth/reject-next/{count} para configurar cuantas rechaza.
        /// </summary>
        [HttpGet("protected-unstable")]
        public IActionResult GetProtectedUnstable()
        {
            if (!Request.Headers.TryGetValue("Authorization", out var authHeader)
                || !authHeader.ToString().StartsWith("Bearer "))
            {
                return Unauthorized(new { Error = "Token no proporcionado" });
            }

            var callNumber = Interlocked.Increment(ref _protectedCallCount);
            var remainingRejects = Interlocked.Decrement(ref _rejectNextCalls);

            if (remainingRejects >= 0)
            {
                return Unauthorized(new
                {
                    Error = "Token expirado",
                    CallNumber = callNumber
                });
            }

            return Ok(new
            {
                Message = "Acceso concedido despues de reintentos",
                CallNumber = callNumber,
                Timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Configura cuantas llamadas a /protected-unstable seran rechazadas con 401.
        /// Esto permite probar distintos escenarios de reintentos.
        /// </summary>
        [HttpPut("reject-next/{count}")]
        public IActionResult SetRejectCount(int count)
        {
            Interlocked.Exchange(ref _rejectNextCalls, count);
            Interlocked.Exchange(ref _protectedCallCount, 0);

            return Ok(new
            {
                Message = $"Las proximas {count} llamadas a /protected-unstable seran rechazadas con 401"
            });
        }
    }
}
