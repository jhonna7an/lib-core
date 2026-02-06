using Codi.Core.Diagnostics.ExceptionHandling;
using Codi.Core.Http;
using Scalar.AspNetCore;
using System.Net;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Configurar ExceptionHandler global con status 202 para errores
builder.Services.AddGlobalExceptionHandler(options =>
{
    options.TrackingHeaderName = "X-Tracking-Id";
    options.ServiceName = "Codi.Api.Sample";
    options.EnableCustomizeHttpStatus = true;
    options.CustomizeErrorHttpStatus = (int)HttpStatusCode.Accepted; // 202
});

// Configurar HttpService para llamadas entre servicios
builder.Services.AddHttpService();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Usar el ExceptionHandler global
app.UseGlobalExceptionHandler();

app.UseAuthorization();
app.MapControllers();

app.Run();
