using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public interface IExceptionHandler
    {
        Task HandleException(IExceptionHandlerFeature contextFeature, HttpContext context);
    }
}
