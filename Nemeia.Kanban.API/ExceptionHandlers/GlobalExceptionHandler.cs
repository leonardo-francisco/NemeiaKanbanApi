using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Nemeia.Kanban.Domain.Shared.Exceptions;

namespace Nemeia.Kanban.API.ExceptionHandlers
{
    public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var problemDetails = exception switch
            {
                ValidationException validationException =>
                    HandleValidationException(validationException),

                DomainException domainException =>
                    CreateProblem(
                        StatusCodes.Status400BadRequest,
                        "Domain validation error",
                        domainException.Message),

                UnauthorizedAccessException =>
                    CreateProblem(
                        StatusCodes.Status401Unauthorized,
                        "Unauthorized",
                        "Authentication is required."),

                DbUpdateConcurrencyException =>
                    CreateProblem(
                        StatusCodes.Status409Conflict,
                        "Concurrency conflict",
                        "The resource was modified by another operation. Refresh and try again."),

                DbUpdateException dbException
                    when dbException.InnerException is SqlException
                    {
                        Number: 2601 or 2627
                    } =>
                    CreateProblem(
                        StatusCodes.Status409Conflict,
                        "Duplicate resource",
                        "A resource with the same unique value already exists."),

                _ => CreateProblem(
                    StatusCodes.Status500InternalServerError,
                    "Internal server error",
                    "An unexpected error occurred.")
            };

            problemDetails.Instance =
                httpContext.Request.Path.Value;

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            if (problemDetails.Status >= 500)
            {
                logger.LogError(
                    exception,
                    "Unexpected error. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }
            else
            {
                logger.LogWarning(
                    "Request failed. Status: {Status}. TraceId: {TraceId}",
                    problemDetails.Status,
                    httpContext.TraceIdentifier);
            }

            httpContext.Response.StatusCode =
                problemDetails.Status ??
                StatusCodes.Status500InternalServerError;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }

        private static ProblemDetails HandleValidationException(
            ValidationException exception)
        {
            var errors = exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(error => error.ErrorMessage)
                        .Distinct()
                        .ToArray());

            return new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation error",
                Detail = "One or more validation errors occurred."
            };
        }

        private static ProblemDetails CreateProblem(
            int status,
            string title,
            string detail)
        {
            return new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };
        }
    }
}
