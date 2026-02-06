using Microsoft.Extensions.DependencyInjection;
using Codi.Core.Exceptions;
using Codi.Core.Diagnostics.ExceptionHandling;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public class ExceptionHandlerFactory : IExceptionHandlerFactory
    {
        public readonly IServiceProvider _serviceProvider;

        public ExceptionHandlerFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IExceptionHandler CreateHandler(Exception exception)
        {
            return exception switch
            {
                IBaseException _ => _serviceProvider.GetRequiredService<IBaseActionExceptionHandler>(),
                _ => _serviceProvider.GetRequiredService<IUnhandledExceptionHandler>()
            };
        }
    }
}
