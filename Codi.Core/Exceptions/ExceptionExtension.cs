using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;

namespace Codi.Core.Exceptions
{
    public static class ExceptionExtension
    {
        public static Exception GetInnerException(this Exception exception, Exception innerException)
        {
            if (innerException == null) return exception;

            return GetInnerException(exception, innerException.InnerException!);
        }

        public static Exception CompleteStack(
            this Exception exception,
            ExceptionStatusEnum exceptionStatus
        )
        {
            ExceptionStack exceptionStack = ExceptionStack.Instance()
                    .AddDetail(ExceptionStatusEnum.Unsolved, exception);

            exceptionStack.AddDetail(exceptionStatus, exception);
            return exception;
        }

        public static Exception CompleteStack(
            this Exception exception,
            ExceptionStatusEnum exceptionStatus,
            Type type
        )
        {
            ExceptionStack exceptionStack = ExceptionStack.Instance()
                    .AddDetail(ExceptionStatusEnum.Unsolved, exception, type);

            exceptionStack.AddDetail(exceptionStatus, exception, type);
            return exception;
        }

        public static Exception CompleteStack(
            this Exception exception,
            ExceptionStack exceptionStack,
            ExceptionStatusEnum exceptionStatus,
            Type type
        )
        {
            exceptionStack.AddDetail(exceptionStatus, exception, type);
            return exception;
        }

        public static T AddExceptionStack<T>(this T exception, ExceptionStack exceptionStack)
            where T : IBaseException
        {
            if (exceptionStack is null)
                throw new InvalidOperationException("La Excepcion no debe ser nula");

            exception.ExceptionStack = exceptionStack;
            return exception;
        }

        public static T AddExceptionStack<T>(this T exception, string message, ExceptionStatusEnum exceptionStatus)
            where T : IBaseException
        {
            if (exception is null)
                throw new InvalidOperationException("La Excepcion no debe ser nula");

            exception.ExceptionStack = ExceptionStack
                    .Instance()
                    .AddDetail(exceptionStatus, exception.GetType(), message);

            return exception;
        }

        public static T AddExceptionStackDetail<T>(this T exception, string message, ExceptionStatusEnum exceptionStatus)
            where T : IBaseException
        {
            if (exception is null || exception.ExceptionStack is null)
                throw new InvalidOperationException("El atributo Exception Stack no debe ser nulo");

            exception.ExceptionStack.AddDetail(exceptionStatus, exception.GetType(), message);
            return exception;
        }

        public static T AddExceptionStackDetails<T>(this T exception, ExceptionStatusEnum exceptionStatus, List<ErrorPropagationDetailViewModel>? errorPropagationDetails)
            where T : IBaseException
        {
            if (exception is null || exception.ExceptionStack is null)
                throw new InvalidOperationException("El atributo Exception Stack no debe ser nulo");

            if (errorPropagationDetails is null || !errorPropagationDetails.Any())
                return exception;

            errorPropagationDetails.ForEach(error => exception.AddExceptionStackDetail(error.Message, exceptionStatus));
            return exception;
        }

        public static BadRequestException AddErrorPropagationDetail(this BadRequestException exception, string target, string message)
        {
            if (exception is null || exception.ErrorDetails is null)
                throw new InvalidOperationException("La excepción no debe ser nula");

            exception.ErrorDetails.Add(new ErrorPropagationDetailViewModel { Target = target, Message = message, ErrorPropagationDetailTypeEnum = ErrorPropagationDetailTypesEnum.Validation });
            exception.AddExceptionStackDetail($"{target}: {message}", ExceptionStatusEnum.Solved);

            return exception;
        }
    }
}
