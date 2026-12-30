using SupportTicketSystem.Application.Exceptions;
using SupportTicketSystem.Domain.Exceptions;

namespace SupportTicketSystem.Api.Middleware;

public class ExceptionHandlingMiddleware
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
        catch (Exception exception)
        {
            var (status, message) = exception switch
            {
                DomainException e => (StatusCodes.Status400BadRequest, e.Message),
                NotFoundException e => (StatusCodes.Status404NotFound, e.Message),
                ConflictException e => (StatusCodes.Status409Conflict, e.Message),
                InvalidCredentialsException e => (StatusCodes.Status401Unauthorized, e.Message),
                UnauthorizedAccessException e => (StatusCodes.Status401Unauthorized, e.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Unhandled exception");

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { status, error = message });
        }
    }
}