using Codi.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Codi.Core.Api.Sample.Controllers
{
    /// <summary>
    /// Simula el Servicio B - Lanza excepciones que son capturadas por el ExceptionHandler global
    /// y devuelve 202 con el body de error propagado
    /// </summary>
    [ApiController]
    [Route("api/service-b")]
    public class ServiceBController : ControllerBase
    {
        [HttpGet("not-found")]
        public IActionResult ThrowNotFound()
        {
            throw ResourceNotFoundException.Instance("Recurso no encontrado en Service B");
        }

        [HttpGet("bad-request")]
        public IActionResult ThrowBadRequest()
        {
            var exception = BadRequestException.Instance();
            exception.ErrorDetails.Add(new Codi.Core.ErrorPropagation.ErrorPropagationDetailViewModel
            {
                Target = "campo1",
                Message = "El campo1 es requerido"
            });
            exception.ErrorDetails.Add(new Codi.Core.ErrorPropagation.ErrorPropagationDetailViewModel
            {
                Target = "campo2",
                Message = "El campo2 debe ser mayor a 0"
            });
            throw exception;
        }

        [HttpGet("unauthorized")]
        public IActionResult ThrowUnauthorized()
        {
            throw UnauthorizedException.Instance("Token invalido o expirado");
        }

        [HttpGet("forbidden")]
        public IActionResult ThrowForbidden()
        {
            throw ForbiddenException.Instance("No tiene permisos para acceder a este recurso");
        }

        [HttpGet("conflict")]
        public IActionResult ThrowConflict()
        {
            throw ConflictException.Instance("El recurso ya existe");
        }

        [HttpGet("timeout")]
        public IActionResult ThrowTimeout()
        {
            throw TimeOutException.Instance("El servicio externo no respondio a tiempo");
        }

        [HttpGet("service-unavailable")]
        public IActionResult ThrowServiceUnavailable()
        {
            throw ServiceUnavailableException.Instance("El servicio no esta disponible temporalmente");
        }

        [HttpGet("custom/{statusCode}")]
        public IActionResult ThrowCustom(int statusCode)
        {
            // Simula una excepcion custom con un statusCode especifico
            throw new CustomPaymentException($"Error de pago con status {statusCode}", statusCode);
        }

        [HttpGet("success")]
        public IActionResult Success()
        {
            return Ok(new { Message = "Operacion exitosa", Timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Simula un error de base de datos con innerExceptions anidadas.
        /// La cadena es: SqlException -> TimeoutException -> InvalidOperationException
        /// BaseException.ExtractInnerExceptionDetails extrae los mensajes unicos y descarta los redundantes.
        /// </summary>
        [HttpGet("inner-exception/db-error")]
        public IActionResult ThrowDbErrorWithInnerException()
        {
            try
            {
                try
                {
                    throw new InvalidOperationException("Connection pool exhausted");
                }
                catch (Exception ex1)
                {
                    throw new TimeoutException("Timeout esperando conexion disponible del pool", ex1);
                }
            }
            catch (Exception ex)
            {
                throw IntegrationServiceException.Instance("BaseDeDatos", ex);
            }
        }

        /// <summary>
        /// Simula un error de serializacion JSON con innerException.
        /// Muestra como se preserva el detalle tecnico del error original.
        /// </summary>
        [HttpGet("inner-exception/json-error")]
        public IActionResult ThrowJsonErrorWithInnerException()
        {
            try
            {
                var json = "{ invalid json }";
                System.Text.Json.JsonSerializer.Deserialize<object>(json);
                return Ok();
            }
            catch (Exception ex)
            {
                throw JsonSerializationException.Instance(
                    "Error al deserializar la respuesta del servicio de pagos", ex);
            }
        }

        /// <summary>
        /// Simula un error HTTP donde la causa raiz es un SocketException.
        /// Cadena: HttpRequestException -> SocketException
        /// </summary>
        [HttpGet("inner-exception/http-error")]
        public IActionResult ThrowHttpErrorWithInnerException()
        {
            try
            {
                try
                {
                    throw new System.Net.Sockets.SocketException(10061); // Connection refused
                }
                catch (Exception ex1)
                {
                    throw new HttpRequestException("Error al conectar con el servicio de notificaciones", ex1);
                }
            }
            catch (Exception ex)
            {
                throw HttpException.Instance(
                    "Fallo la integracion con el servicio de notificaciones", ex);
            }
        }

        /// <summary>
        /// Simula innerExceptions con mensajes redundantes para verificar la deduplicacion.
        /// La cadena tiene mensajes que se contienen entre si - solo se preservan los unicos.
        /// </summary>
        [HttpGet("inner-exception/redundant-messages")]
        public IActionResult ThrowRedundantInnerExceptions()
        {
            try
            {
                try
                {
                    throw new InvalidOperationException("Error en el proceso");
                }
                catch (Exception ex1)
                {
                    // Este mensaje contiene al anterior, deberia ser filtrado como redundante
                    try
                    {
                        throw new ApplicationException("Error en el proceso de validacion del usuario", ex1);
                    }
                    catch (Exception ex2)
                    {
                        // Este es completamente diferente, deberia aparecer
                        throw new ArgumentException("El campo 'email' tiene un formato invalido", ex2);
                    }
                }
            }
            catch (Exception ex)
            {
                throw UnhandledProcessException.Instance(
                    "Error en el proceso de registro de usuario", ex);
            }
        }

        /// <summary>
        /// Simula un error de stored procedure con innerException y statusCode dinamico.
        /// </summary>
        [HttpGet("inner-exception/sp-error")]
        public IActionResult ThrowStoreProcedureWithInnerException()
        {
            try
            {
                throw new InvalidOperationException(
                    "Violation of UNIQUE KEY constraint 'UQ_Users_Email'. " +
                    "Cannot insert duplicate key in object 'dbo.Users'.");
            }
            catch (Exception ex)
            {
                throw StoreProcedureExecutedException.Instance(409, ex);
            }
        }

        /// <summary>
        /// Simula un error propagado de otro microservicio con innerException.
        /// Util cuando se re-lanza una excepcion atrapada de otro servicio con contexto adicional.
        /// </summary>
        [HttpGet("inner-exception/propagated")]
        public IActionResult ThrowPropagatedWithInnerException()
        {
            try
            {
                throw new HttpRequestException("Service upstream respondio con 502 Bad Gateway");
            }
            catch (Exception ex)
            {
                throw PropagatedHttpException.Instance(
                    "El servicio de facturacion no esta disponible", 502, ex);
            }
        }
    }

    /// <summary>
    /// Excepcion custom de ejemplo con statusCode dinamico.
    /// Usa skipAttributeValidation porque el statusCode es variable.
    /// </summary>
    public class CustomPaymentException : BaseException
    {
        public CustomPaymentException(string message, int statusCode)
            : base(message, Codi.Core.ErrorPropagation.ErrorPropagationDetailTypesEnum.Business, statusCode, skipAttributeValidation: true) { }

        public static CustomPaymentException Instance(string message, int statusCode)
            => new(message, statusCode);
    }
}
