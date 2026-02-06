using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;

namespace Codi.Core.Http
{
    public static class HttpExceptionExtension
    {
        private const int DefaultMaxDepth = 10;

        public static HttpException HandleInnerException(
            this HttpException httpException,
            Exception? exception,
            int maxDepth = DefaultMaxDepth)
        {
            if (exception == null || maxDepth <= 0)
                return httpException;

            HandleInnerException(httpException, exception.InnerException, maxDepth - 1);

            httpException.AddExceptionStackDetail(exception.Message, ExceptionStatusEnum.Unsolved);
            return httpException;
        }
    }
}
