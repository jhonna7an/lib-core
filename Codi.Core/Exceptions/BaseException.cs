using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    public abstract class BaseException : Exception, IBaseException
    {
        private static readonly ConcurrentDictionary<Type, bool> _validatedTypes = new();

        public int StatusCode { get; }
        public ExceptionStack ExceptionStack { get; set; }
        public ErrorPropagationDetailTypesEnum ErrorPropagationDetailType { get; }

        /// <summary>
        /// Constructor principal - requiere HttpStatusCode y valida que coincida con el atributo.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode)
            : base(message)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = (int)statusCode;
            ExceptionStack = ExceptionStack.Instance();

            ValidateHasAttribute();
        }

        /// <summary>
        /// Constructor con ExceptionStack - requiere HttpStatusCode y valida que coincida con el atributo.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode,
            ExceptionStack exceptionStack)
            : base(message)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = (int)statusCode;
            ExceptionStack = exceptionStack;

            ValidateHasAttribute();
        }

        /// <summary>
        /// Constructor principal con innerException - preserva la excepcion original y extrae mensajes unicos de la cadena.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode,
            Exception innerException
        )
            : base(message, innerException)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = (int)statusCode;
            ExceptionStack = ExceptionStack.Instance();

            ValidateHasAttribute();
            ExceptionStack.ExtractInnerExceptionDetails(this);
        }

        /// <summary>
        /// Constructor con ExceptionStack e innerException - preserva la excepcion original y extrae mensajes unicos de la cadena.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode,
            ExceptionStack exceptionStack,
            Exception innerException)
            : base(message, innerException)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = (int)statusCode;
            ExceptionStack = exceptionStack;

            ValidateHasAttribute();
            ExceptionStack.ExtractInnerExceptionDetails(this);
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico (ej: PropagatedHttpException).
        /// NO valida atributo porque el statusCode es variable.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            bool skipAttributeValidation)
            : base(message)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = dynamicStatusCode;
            ExceptionStack = ExceptionStack.Instance();
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico + ExceptionStack.
        /// NO valida atributo porque el statusCode es variable.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            ExceptionStack exceptionStack,
            bool skipAttributeValidation
        )
            : base(message)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = dynamicStatusCode;
            ExceptionStack = exceptionStack;
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico + innerException.
        /// NO valida atributo porque el statusCode es variable.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            Exception innerException,
            bool skipAttributeValidation)
            : base(message, innerException)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = dynamicStatusCode;
            ExceptionStack = ExceptionStack.Instance();

            ExceptionStack.ExtractInnerExceptionDetails(this);
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico + ExceptionStack + innerException.
        /// NO valida atributo porque el statusCode es variable.
        /// </summary>
        protected BaseException(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            ExceptionStack exceptionStack,
            Exception innerException,
            bool skipAttributeValidation)
            : base(message, innerException)
        {
            ErrorPropagationDetailType = errorType;
            StatusCode = dynamicStatusCode;
            ExceptionStack = exceptionStack;

            ExceptionStack.ExtractInnerExceptionDetails(this);
        }

        private void ValidateHasAttribute()
        {
            var type = GetType();

            if (_validatedTypes.ContainsKey(type))
                return;

            var attribute = type.GetCustomAttribute<HttpStatusCodeMappingAttribute>();

            if (attribute is null)
                throw new InvalidOperationException(
                    $"La excepcion '{type.Name}' debe tener el atributo [HttpStatusCodeMapping]");

            if ((int)attribute.StatusCode != StatusCode)
                throw new InvalidOperationException(
                    $"La excepcion '{type.Name}' tiene StatusCode={StatusCode} en el constructor pero el atributo dice {(int)attribute.StatusCode}. Deben coincidir.");

            _validatedTypes.TryAdd(type, true);
        }
    }
}
