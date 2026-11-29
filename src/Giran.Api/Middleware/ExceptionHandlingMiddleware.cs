using System.Net;
using System.Text.Json;
using FluentValidation;
using Giran.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Giran.Api.Middleware;

/// <summary>Turns expected exceptions into RFC 7807 problem responses.</summary>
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
            var (status, title, errors) = exception switch
            {
                ValidationException validation => (HttpStatusCode.BadRequest, "Validation failed",
                    validation.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
                NotFoundException => (HttpStatusCode.NotFound, exception.Message, (Dictionary<string, string[]>?)null),
                ForbiddenException => (HttpStatusCode.Forbidden, exception.Message, null),
                ConflictException => (HttpStatusCode.Conflict, exception.Message, null),
                BadRequestException => (HttpStatusCode.BadRequest, exception.Message, null),
                InvalidOperationException => (HttpStatusCode.BadRequest, exception.Message, null),
                _ => (HttpStatusCode.InternalServerError, "Something went wrong. Please try again.", null)
            };

            if (status == HttpStatusCode.InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception on {Path}", context.Request.Path);
            }
            else
            {
                _logger.LogInformation("Handled {Status} on {Path}: {Message}", (int)status, context.Request.Path, exception.Message);
            }

            var problem = new ProblemDetails
            {
                Status = (int)status,
                Title = title,
                Type = $"https://httpstatuses.io/{(int)status}",
                Instance = context.Request.Path
            };

            if (errors is not null)
            {
                problem.Extensions["errors"] = errors;
            }

            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
