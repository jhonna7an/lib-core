using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Codi.Core.ErrorPropagation;
using Codi.Core.Diagnostics;
using Codi.Core.Diagnostics.ExceptionHandling;
using System.Text.Json;

namespace Codi.Core.Diagnostics.ExceptionHandling
{
    public class UnhandledExceptionHandler : IUnhandledExceptionHandler
    {
        private readonly GlobalExceptionHandlerOptions _options;

        public UnhandledExceptionHandler(IOptions<GlobalExceptionHandlerOptions> options)
        {
            _options = options.Value;
        }

        public async Task HandleException(IExceptionHandlerFeature contextFeature, HttpContext context)
        {
            ILogger<UnhandledExceptionHandler> logger = context.RequestServices.GetRequiredService<ILogger<UnhandledExceptionHandler>>();
            Exception exception = contextFeature.Error;

            ExceptionStack exceptionStack = ExceptionStack.Instance()
                    .AddDetail(ExceptionStatusEnum.Unsolved, contextFeature.Error, exception.GetType())
                    .ExtractInnerExceptionDetails(exception);

            await exceptionStack.CompleteByContext(context);

            ErrorPropagationViewModel errorPropagation = ErrorPropagationViewModel
                .Instance("Ocurrió un error interno que no tuvo el manejo adecuado", StatusCodes.Status500InternalServerError, exceptionStack.Id.ToString())
                .AddDetail(contextFeature.Error.Message, ErrorPropagationDetailTypesEnum.Internal);

            if (!string.IsNullOrEmpty(_options.ServiceName))
                errorPropagation.Source = ErrorSourceViewModel.Create(_options.ServiceName, exception);

            string response = JsonSerializer.Serialize(errorPropagation, _options.SerializerOptions);

            context.Response.StatusCode = _options.EnableCustomizeHttpStatus ? _options.CustomizeErrorHttpStatus!.Value : StatusCodes.Status500InternalServerError;

            if (logger.IsEnabled(LogLevel.Warning))
                logger.LogWarning($"UNHANDLED EXCEPTION HANDLER: {JsonSerializer.Serialize(exceptionStack)}");
            await context.Response.WriteAsync(response);
        }
    }
}
