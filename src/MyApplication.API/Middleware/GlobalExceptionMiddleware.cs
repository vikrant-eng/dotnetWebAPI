using FluentValidation;
using MyApplication.API.DTOs;
using MyApplication.Domain.Exceptions;

namespace MyApplication.API.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception exception) when (!context.RequestAborted.IsCancellationRequested)
        {
            var (status, message, errors) = exception switch
            {
                ValidationException validation => (StatusCodes.Status400BadRequest, "Validation failed.", validation.Errors
                    .GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
                NotFoundException => (StatusCodes.Status404NotFound, exception.Message, null),
                ConflictException => (StatusCodes.Status409Conflict, exception.Message, null),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", null)
            };
            if (status >= 500) logger.LogError(exception, "Unhandled exception for request {Method} {Path}; trace {TraceId}", context.Request.Method, context.Request.Path, context.TraceIdentifier);
            else logger.LogInformation(exception, "Request failed with status {StatusCode}; trace {TraceId}", status, context.TraceIdentifier);
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message, errors), context.RequestAborted);
        }
    }
}
