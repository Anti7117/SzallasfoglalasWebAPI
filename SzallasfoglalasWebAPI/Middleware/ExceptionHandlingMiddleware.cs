using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SzallasfoglalasWebAPI.Exceptions;

namespace SzallasfoglalasWebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private const int SqliteConstraintErrorCode = 19;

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
                await WriteProblemAsync(context, exception);
            }
        }

        private async Task WriteProblemAsync(HttpContext context, Exception exception)
        {
            var (statusCode, title, detail) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Az erőforrás nem található.", exception.Message),
                ConflictException => (StatusCodes.Status409Conflict, "Ütköző kérés.", exception.Message),
                BusinessRuleException => (StatusCodes.Status422UnprocessableEntity, "Üzleti szabály megsértése.", exception.Message),
                DbUpdateException { InnerException: SqliteException { SqliteErrorCode: SqliteConstraintErrorCode } } =>
                    (StatusCodes.Status409Conflict, "Adatbázis-megszorítás megsértése.", "Az adat ütközik egy meglévő rekorddal vagy egy adatbázis-megszorítással."),
                _ => (StatusCodes.Status500InternalServerError, "Váratlan szerverhiba.", "A kérés feldolgozása közben váratlan hiba történt.")
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Váratlan hiba a(z) {Method} {Path} kérés feldolgozásakor.", context.Request.Method, context.Request.Path);
            }
            else
            {
                _logger.LogWarning("{StatusCode} válasz a(z) {Method} {Path} kérésre: {Detail}", statusCode, context.Request.Method, context.Request.Path, exception.Message);
            }

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}
