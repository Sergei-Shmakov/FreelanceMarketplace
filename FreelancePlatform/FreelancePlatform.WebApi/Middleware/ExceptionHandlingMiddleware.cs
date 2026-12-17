using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FreelancePlatform.WebApi.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // Клиент сам прервал запрос. Это не ошибка сервера и не повод формировать HTTP 500.
            return;
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            var statusCode = GetStatusCode(exception);
            var title = statusCode switch
            {
                StatusCodes.Status400BadRequest => "Некорректный запрос",
                StatusCodes.Status401Unauthorized => "Требуется авторизация",
                StatusCodes.Status403Forbidden => "Недостаточно прав",
                StatusCodes.Status404NotFound => "Ресурс не найден",
                StatusCodes.Status409Conflict => "Конфликт данных",
                _ => "Внутренняя ошибка сервера"
            };

            if (statusCode >= 500)
                logger.LogError(exception, "Unhandled API exception for {Path}", context.Request.Path);
            else
                logger.LogWarning("API request failed with {StatusCode}: {Message}", statusCode, exception.Message);

            var details = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode >= 500
                    ? "Во время обработки запроса произошла внутренняя ошибка."
                    : exception.Message,
                Instance = context.Request.Path
            };

            details.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(details, context.RequestAborted);
        }
    }

    private static int GetStatusCode(Exception exception)
    {
        if (exception is UnauthorizedAccessException or InvalidUserRoleException)
            return StatusCodes.Status403Forbidden;

        if (exception is KeyNotFoundException)
            return StatusCodes.Status404NotFound;

        if (exception is DomainException or ValidationException or ArgumentException)
            return StatusCodes.Status400BadRequest;

        if (exception is InvalidOperationException)
            return StatusCodes.Status409Conflict;

        var postgresException = FindPostgresException(exception);

        if (postgresException?.SqlState is PostgresErrorCodes.UniqueViolation
            or PostgresErrorCodes.ForeignKeyViolation
            or PostgresErrorCodes.CheckViolation)
        {
            return StatusCodes.Status409Conflict;
        }

        return StatusCodes.Status500InternalServerError;
    }

    private static PostgresException? FindPostgresException(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException!)
        {
            if (current is PostgresException postgresException)
                return postgresException;
        }

        return null;
    }
}
