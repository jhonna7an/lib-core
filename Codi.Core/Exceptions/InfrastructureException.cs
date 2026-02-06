using System.Net;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class UnhandledProcessException : BaseException
    {
        private const string DefaultMessage = "Ocurrio un error que no tuvo el manejo adecuado";

        private UnhandledProcessException()
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private UnhandledProcessException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private UnhandledProcessException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, exceptionStack) { }

        private UnhandledProcessException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, innerException) { }

        public static UnhandledProcessException Instance()
            => new();

        public static UnhandledProcessException Instance(string message)
            => new(message);

        public static UnhandledProcessException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static UnhandledProcessException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class IntegrationServiceException : BaseException
    {
        private IntegrationServiceException(string service)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private IntegrationServiceException(string service, ExceptionStack exceptionStack)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, exceptionStack) { }

        private IntegrationServiceException(string service, Exception innerException)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, innerException) { }

        public static IntegrationServiceException Instance(string service)
            => new(service);

        public static IntegrationServiceException Instance(string service, ExceptionStack exceptionStack)
            => new(service, exceptionStack);

        public static IntegrationServiceException Instance(string service, Exception innerException)
            => new(service, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class NullIntegrationReferenceException : BaseException
    {
        private NullIntegrationReferenceException(string service)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private NullIntegrationReferenceException(string service, ExceptionStack exceptionStack)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, exceptionStack) { }

        private NullIntegrationReferenceException(string service, Exception innerException)
            : base($"Ocurrio un error en la integracion del servicio {service}", ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, innerException) { }

        public static NullIntegrationReferenceException Instance(string service)
            => new(service);

        public static NullIntegrationReferenceException Instance(string service, ExceptionStack exceptionStack)
            => new(service, exceptionStack);

        public static NullIntegrationReferenceException Instance(string service, Exception innerException)
            => new(service, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.GatewayTimeout)]
    public class TimeOutException : BaseException
    {
        private TimeOutException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.GatewayTimeout) { }

        private TimeOutException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.GatewayTimeout, exceptionStack) { }

        private TimeOutException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.GatewayTimeout, innerException) { }

        public static TimeOutException Instance(string message)
            => new(message);

        public static TimeOutException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static TimeOutException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class JsonSerializationException : BaseException
    {
        private JsonSerializationException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private JsonSerializationException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, exceptionStack) { }

        private JsonSerializationException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, innerException) { }

        public static JsonSerializationException Instance(string message)
            => new(message);

        public static JsonSerializationException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static JsonSerializationException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class HttpException : BaseException
    {
        private HttpException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError) { }

        private HttpException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, exceptionStack) { }

        private HttpException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError, innerException) { }

        public static HttpException Instance(string message)
            => new(message);

        public static HttpException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static HttpException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.ServiceUnavailable)]
    public class ServiceUnavailableException : BaseException
    {
        public bool RequireSpecialHandler { get; }

        private ServiceUnavailableException(string message, bool requireSpecialHandler = false)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.ServiceUnavailable)
        {
            RequireSpecialHandler = requireSpecialHandler;
        }

        private ServiceUnavailableException(string message, ExceptionStack exceptionStack, bool requireSpecialHandler = false)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.ServiceUnavailable, exceptionStack)
        {
            RequireSpecialHandler = requireSpecialHandler;
        }

        private ServiceUnavailableException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.ServiceUnavailable, innerException) { }

        public static ServiceUnavailableException Instance(string message)
            => new(message);

        public static ServiceUnavailableException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static ServiceUnavailableException Instance(string message, ExceptionStack exceptionStack, bool requireSpecialHandler)
            => new(message, exceptionStack, requireSpecialHandler);

        public static ServiceUnavailableException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    /// <summary>
    /// Excepcion para errores de base de datos con statusCode dinamico.
    /// No tiene atributo porque el statusCode es variable.
    /// </summary>
    public class StoreProcedureExecutedException : BaseException
    {
        private const string DefaultMessage = "Ocurrio un error al intentar acceder a la base de datos";

        private StoreProcedureExecutedException(int statusCode)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Database, statusCode, skipAttributeValidation: true) { }

        private StoreProcedureExecutedException(ExceptionStack exceptionStack)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Database, 500, exceptionStack, skipAttributeValidation: true) { }

        private StoreProcedureExecutedException(int statusCode, ExceptionStack exceptionStack)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Database, statusCode, exceptionStack, skipAttributeValidation: true) { }

        private StoreProcedureExecutedException(int statusCode, Exception innerException)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Database, statusCode, innerException, skipAttributeValidation: true) { }

        public static StoreProcedureExecutedException Instance(int statusCode)
            => new(statusCode);

        public static StoreProcedureExecutedException Instance(ExceptionStack exceptionStack)
            => new(exceptionStack);

        public static StoreProcedureExecutedException Instance(int statusCode, ExceptionStack exceptionStack)
            => new(statusCode, exceptionStack);

        public static StoreProcedureExecutedException Instance(int statusCode, Exception innerException)
            => new(statusCode, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.Conflict)]
    public class InvalidPreconditionValueException : BaseException
    {
        private InvalidPreconditionValueException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.Conflict) { }

        private InvalidPreconditionValueException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.Conflict, exceptionStack) { }

        private InvalidPreconditionValueException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.Conflict, innerException) { }

        public static InvalidPreconditionValueException Instance(string message)
            => new(message);

        public static InvalidPreconditionValueException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static InvalidPreconditionValueException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class InvalidEnvironmentVariableException : BaseExceptionWithDetails
    {
        private const string DefaultMessage = "Ocurrio un error al procesar la solicitud";

        private InvalidEnvironmentVariableException(string environmentVariableKey)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Environment, HttpStatusCode.InternalServerError,
                   CreateErrorDetails(environmentVariableKey))
        {
            ExceptionStack = CreateExceptionStack(environmentVariableKey);
        }

        private static List<ErrorPropagationDetailViewModel> CreateErrorDetails(string key) =>
        [
            new()
            {
                Message = $"El valor de la variable de entorno \"{key}\" es incorrecto",
                Target = key,
                ErrorPropagationDetailTypeEnum = ErrorPropagationDetailTypesEnum.Environment
            }
        ];

        private ExceptionStack CreateExceptionStack(string key) =>
            new()
            {
                Details =
                [
                    new(this)
                    {
                        Message = $"El valor de la variable de entorno \"{key}\" es incorrecto",
                        ExceptionStatus = ExceptionStatusEnum.Solved.ToString()
                    }
                ]
            };

        public static InvalidEnvironmentVariableException Instance(string environmentVariable)
            => new(environmentVariable);
    }

    [HttpStatusCodeMapping(HttpStatusCode.InternalServerError)]
    public class InvalidCacheValueException : BaseExceptionWithDetails
    {
        private const string DefaultMessage = "Ocurrio un error en el proceso de la solicitud";

        private InvalidCacheValueException(string cacheKey)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Internal, HttpStatusCode.InternalServerError,
                   CreateErrorDetails(cacheKey))
        {
            ExceptionStack = CreateExceptionStack(cacheKey);
        }

        private static List<ErrorPropagationDetailViewModel> CreateErrorDetails(string key) =>
        [
            new()
            {
                Message = $"No se encontro un valor para la clave \"{key}\" en la cache",
                Target = key,
                ErrorPropagationDetailTypeEnum = ErrorPropagationDetailTypesEnum.Internal
            }
        ];

        private ExceptionStack CreateExceptionStack(string key) =>
            new()
            {
                Details =
                [
                    new(this)
                    {
                        Message = $"No se encontro un valor para la clave \"{key}\" en la cache",
                        ExceptionStatus = ExceptionStatusEnum.Solved.ToString()
                    }
                ]
            };

        public static InvalidCacheValueException Instance(string cacheKey)
            => new(cacheKey);
    }

    /// <summary>
    /// Excepcion para propagar errores HTTP de otros servicios preservando el statusCode original.
    /// Se usa cuando el statusCode no tiene un mapeo especifico en el ExceptionFactory.
    /// No tiene atributo porque el statusCode es variable.
    /// </summary>
    public class PropagatedHttpException : BaseException
    {
        public int OriginalStatusCode { get; }

        private PropagatedHttpException(string message, int statusCode)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, statusCode, skipAttributeValidation: true)
        {
            OriginalStatusCode = statusCode;
        }

        private PropagatedHttpException(string message, int statusCode, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, statusCode, exceptionStack, skipAttributeValidation: true)
        {
            OriginalStatusCode = statusCode;
        }

        private PropagatedHttpException(string message, int statusCode, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Internal, statusCode, innerException, skipAttributeValidation: true)
        {
            OriginalStatusCode = statusCode;
        }

        public static PropagatedHttpException Instance(string message, int statusCode)
            => new(message, statusCode);

        public static PropagatedHttpException Instance(string message, int statusCode, ExceptionStack exceptionStack)
            => new(message, statusCode, exceptionStack);

        public static PropagatedHttpException Instance(string message, int statusCode, Exception innerException)
            => new(message, statusCode, innerException);
    }
}
