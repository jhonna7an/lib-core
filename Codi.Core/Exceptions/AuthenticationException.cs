using System.Net;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    [HttpStatusCodeMapping(HttpStatusCode.Unauthorized)]
    public class UnauthorizedException : BaseException
    {
        private UnauthorizedException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Unauthorized) { }

        private UnauthorizedException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Unauthorized, exceptionStack) { }

        private UnauthorizedException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Unauthorized, innerException) { }

        public static UnauthorizedException Instance(string message)
            => new(message);

        public static UnauthorizedException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static UnauthorizedException Instance(string message, Exception innerException)
            => new(message, innerException);
    }

    [HttpStatusCodeMapping(HttpStatusCode.Forbidden)]
    public class ForbiddenException : BaseException
    {
        private ForbiddenException(string message)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Forbidden) { }

        private ForbiddenException(string message, ExceptionStack exceptionStack)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Forbidden, exceptionStack) { }

        private ForbiddenException(string message, Exception innerException)
            : base(message, ErrorPropagationDetailTypesEnum.Security, HttpStatusCode.Forbidden, innerException) { }

        public static ForbiddenException Instance(string message)
            => new(message);

        public static ForbiddenException Instance(string message, ExceptionStack exceptionStack)
            => new(message, exceptionStack);

        public static ForbiddenException Instance(string message, Exception innerException)
            => new(message, innerException);
    }
}
