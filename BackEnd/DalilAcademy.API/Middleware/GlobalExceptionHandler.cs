using SafeDrive.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace SafeDrive.API.Middleware
{
    public class GlobalExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
    HttpContext context, Exception exception, CancellationToken ct)
        {
            var (status, title) = exception switch
            {
                BadRequestException =>(400, "Bad Request"),
                ValidationException => (400, "Validation failed"),
                ArgumentException => (400, "Invalid request"),
                EndOfStreamException => (400, "Invalid image file"),
                NotFoundException => (404, "Resource not found"),
                InvalidFileException => (StatusCodes.Status400BadRequest, "Invalid file"),
                ConflictException => (409, "Conflict"),
                UnauthorizedException =>(401,"Unauthorized"),
                ProfilePhotoUpdateException => (500, "Failed to update profile photo"),
                _ => (500, "An unexpected error occurred")
            };
            if (status == 500) logger.LogError(exception, "Unhandled exception");
            context.Response.StatusCode = status;
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception is NotFoundException or ConflictException ? exception.Message : null
            };
            if (exception is ValidationException ve)
                problem.Extensions["errors"] = ve.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            return await problemDetails.TryWriteAsync(new() { HttpContext = context, ProblemDetails = problem });
        }
    }
}
