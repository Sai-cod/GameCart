
using GameCart.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Exceptions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = GetExceptionDetails(exception);

        if (statusCode == StatusCodes.Status404NotFound ||
            statusCode == StatusCodes.Status409Conflict)
        {
            logger.LogWarning(
                exception,
                "Request failed. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogError(
                exception,
                "An unexpected error occurred. TraceId: {TraceId}",
                httpContext.TraceIdentifier);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Detail)
        GetExceptionDetails(Exception exception)
    {
        return exception switch
        {
            InvalidRequestException =>
                (
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    exception.Message
                ),

            ResourceNotFoundException =>
                (
                    StatusCodes.Status404NotFound,
                    "Resource Not Found",
                    exception.Message
                ),

            ResourceConflictException =>
                (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    exception.Message
                ),

            DbUpdateConcurrencyException =>
                (
                    StatusCodes.Status409Conflict,
                    "Concurrency Conflict",
                    "The resource was modified or deleted by another request."
                ),

            DbUpdateException
            {
                InnerException: SqlException { Number: 547 }
            } =>
                (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    "This operation cannot be completed because the resource is referenced by other records."
                ),

            DbUpdateException =>
                (
                    StatusCodes.Status500InternalServerError,
                    "Database Update Error",
                    "An error occurred while saving data."
                ),

            _ =>
                (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred while processing your request."
                )
        };
    }
}
