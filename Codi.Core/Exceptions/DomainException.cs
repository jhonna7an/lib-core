using System.Net;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    [HttpStatusCodeMapping(HttpStatusCode.NotFound)]
    public class ResourceNotFoundException : BaseException
    {
        private ResourceNotFoundException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.NotFound) { }

        private ResourceNotFoundException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.NotFound, exceptionStack) { }

        private ResourceNotFoundException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.NotFound, innerException) { }

        public static ResourceNotFoundException Instance(string message)
            => new(message);

        public static ResourceNotFoundException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static ResourceNotFoundException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.Conflict)]
    public class ConflictException : BaseException
    {
        private ConflictException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.Conflict) { }

        private ConflictException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.Conflict, exceptionStack) { }

        private ConflictException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Business, HttpStatusCode.Conflict, innerException) { }

        public static ConflictException Instance(string message)
            => new(message);

        public static ConflictException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static ConflictException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.BadRequest)]
    public class BadRequestException : BaseExceptionWithDetails
    {
        private const string DefaultMessage = "Existen campos invalidos en el request recibido";

        private BadRequestException()
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Validation, HttpStatusCode.BadRequest) { }

        private BadRequestException(List<ErrorPropagationDetailViewModel> errors)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Validation, HttpStatusCode.BadRequest, errors) { }

        private BadRequestException(List<ErrorPropagationDetailViewModel> errors, ExceptionStack exceptionStack)
            : base(DefaultMessage, ErrorPropagationDetailTypesEnum.Validation, HttpStatusCode.BadRequest, exceptionStack, errors) { }

        public static BadRequestException Instance()
            => new();

        public static BadRequestException Instance(List<ErrorPropagationDetailViewModel> errors)
            => new(errors);

        public static BadRequestException Instance(List<ErrorPropagationDetailViewModel> errors, ExceptionStack exceptionStack)
            => new(errors, exceptionStack);
    }
}
