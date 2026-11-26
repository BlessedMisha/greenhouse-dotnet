using Greenhouse.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Greenhouse.API.Middleware;

// Перехоплює всі необроблені винятки і повертає клієнту ProblemDetails (RFC 7807)
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (status, title) = ex switch
            {
                DeviceNotFoundException => (StatusCodes.Status404NotFound, "Пристрій не знайдено"),
                ArgumentException or InvalidOperationException => (StatusCodes.Status400BadRequest, "Некоректний запит"),
                _ => (StatusCodes.Status500InternalServerError, "Внутрішня помилка сервера")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Необроблена помилка під час {Method} {Path}", context.Request.Method, context.Request.Path);
            else
                _logger.LogWarning("Помилка запиту {Method} {Path}: {Message}", context.Request.Method, context.Request.Path, ex.Message);

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                // для 500 не показуємо клієнту внутрішні деталі
                Detail = status == StatusCodes.Status500InternalServerError ? "Спробуйте пізніше або зверніться до адміністратора." : ex.Message,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problem, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json");
        }
    }
}
