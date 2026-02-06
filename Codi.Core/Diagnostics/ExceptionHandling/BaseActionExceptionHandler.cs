using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;
using Codi.Core.Diagnostics.ExceptionHandling;
using System.Text.Json;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public class BaseActionExceptionHandler : IBaseActionExceptionHandler
    {
        private readonly GlobalExceptionHandlerOptions _options;

        public BaseActionExceptionHandler(IOptions<GlobalExceptionHandlerOptions> options)
        {
            _options = options.Value;
        }

        public async Task HandleException(IExceptionHandlerFeature contextFeature, HttpContext context)
        {
            ILogger<BaseActionExceptionHandler> logger = context.RequestServices.GetRequiredService<ILogger<BaseActionExceptionHandler>>();
            var exception = (IBaseException)contextFeature.Error;

            exception.ExceptionStack ??= ExceptionStack.Instance();

            // Siempre agregar un detail local para este MS
            exception.ExceptionStack.AddDetail(ExceptionStatusEnum.Solved, contextFeature.Error, exception.GetType());

            await exception.ExceptionStack.CompleteByContext(context);

            var errorPropagation = _errorPropagationHandler(contextFeature.Error.Message, exception);

            errorPropagation.Source = exception.ExceptionStack.OriginalSource
                ?? (!string.IsNullOrEmpty(_options.ServiceName)
                    ? ErrorSourceViewModel.Create(_options.ServiceName, contextFeature.Error)
                    : null);

            string response = JsonSerializer.Serialize(errorPropagation, _options.SerializerOptions);

            context.Response.StatusCode = _options.EnableCustomizeHttpStatus ? _options.CustomizeErrorHttpStatus!.Value : exception.StatusCode;

            if (!string.IsNullOrEmpty(_options.TrackingHeaderName) &&
                context.Request.Headers.TryGetValue(_options.TrackingHeaderName, out StringValues value))
            {
                exception.ExceptionStack.ExternalTraceId = value.ToString();
            }

            if (logger.IsEnabled(LogLevel.Warning))
                logger.LogWarning($"BASE ACTION EXCEPTION HANDLER:\n\t{JsonSerializer.Serialize(exception.ExceptionStack)}");
            await context.Response.WriteAsync(response);
        }

        private ErrorPropagationViewModel _errorPropagationHandler(string message, IBaseException exception)
        {
            ErrorPropagationViewModel errorPropagation = ErrorPropagationViewModel
                .Instance(message, exception.StatusCode, exception.ExceptionStack.Id.ToString(), true);

            errorPropagation.Errors = exception is IBaseWithErrorDetailsException baseWithErrorDetailsException && baseWithErrorDetailsException.ErrorDetails != null && baseWithErrorDetailsException.ErrorDetails.Any() ?
                baseWithErrorDetailsException.ErrorDetails :
                exception.ExceptionStack.Details.Select(p => new ErrorPropagationDetailViewModel { Message = p.Message, ErrorPropagationDetailTypeEnum = exception.ErrorPropagationDetailType }).ToList();

            return errorPropagation;
        }
    }
}
