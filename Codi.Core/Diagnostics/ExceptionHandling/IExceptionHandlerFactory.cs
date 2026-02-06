using Codi.Core.Diagnostics.ExceptionHandling;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public interface IExceptionHandlerFactory
    {
        IExceptionHandler CreateHandler(Exception exception);
    }
}
