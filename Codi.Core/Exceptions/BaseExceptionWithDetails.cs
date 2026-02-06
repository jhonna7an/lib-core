using System.Net;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    public abstract class BaseExceptionWithDetails : BaseException, IBaseWithErrorDetailsException
    {
        public List<ErrorPropagationDetailViewModel> ErrorDetails { get; set; }

        protected BaseExceptionWithDetails(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode,
            List<ErrorPropagationDetailViewModel>? errorDetails = null)
            : base(message, errorType, statusCode)
        {
            ErrorDetails = errorDetails ?? [];
        }

        protected BaseExceptionWithDetails(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            HttpStatusCode statusCode,
            ExceptionStack exceptionStack,
            List<ErrorPropagationDetailViewModel>? errorDetails = null)
            : base(message, errorType, statusCode, exceptionStack)
        {
            ErrorDetails = errorDetails ?? [];
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico.
        /// </summary>
        protected BaseExceptionWithDetails(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            bool skipAttributeValidation,
            List<ErrorPropagationDetailViewModel>? errorDetails = null)
            : base(message, errorType, dynamicStatusCode, skipAttributeValidation)
        {
            ErrorDetails = errorDetails ?? [];
        }

        /// <summary>
        /// Constructor para excepciones con statusCode dinamico + ExceptionStack.
        /// </summary>
        protected BaseExceptionWithDetails(
            string message,
            ErrorPropagationDetailTypesEnum errorType,
            int dynamicStatusCode,
            ExceptionStack exceptionStack,
            bool skipAttributeValidation,
            List<ErrorPropagationDetailViewModel>? errorDetails = null)
            : base(message, errorType, dynamicStatusCode, exceptionStack, skipAttributeValidation)
        {
            ErrorDetails = errorDetails ?? [];
        }
    }
}
