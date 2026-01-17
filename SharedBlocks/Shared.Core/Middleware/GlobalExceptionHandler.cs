using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SharedBlocks.Shared.Core.Exceptions;
using SharedBlocks.Shared.Values;
using System.Net;
using System.Text.Json;

namespace SharedBlocks.Shared.Core.Middleware
{
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            ApiResponse<object> response;

            switch (exception)
            {
                case NotFoundException notFoundException:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = ApiResponse<object>.NotFoundResponse(notFoundException.Message);
                    break;

                case BadRequestException badRequestException:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = ApiResponse<object>.ErrorResponse(
                        badRequestException.Message,
                        badRequestException.StatusCode,
                        badRequestException.Errors
                    );
                    break;

                case ValidationException validationException:
                    context.Response.StatusCode = 422;
                    response = ApiResponse<object>.ValidationErrorResponse(
                        validationException.Errors,
                        validationException.Message
                    );
                    break;

                case UnauthorizedException unauthorizedException:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response = ApiResponse<object>.UnauthorizedResponse(unauthorizedException.Message);
                    break;

                case ForbiddenException forbiddenException:
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    response = ApiResponse<object>.ForbiddenResponse(forbiddenException.Message);
                    break;

                case ConflictException conflictException:
                    context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                    response = ApiResponse<object>.ErrorResponse(
                        conflictException.Message,
                        conflictException.StatusCode
                    );
                    break;

                case BaseException baseException:
                    context.Response.StatusCode = baseException.StatusCode;
                    response = ApiResponse<object>.ErrorResponse(
                        baseException.Message,
                        baseException.StatusCode,
                        baseException.Errors
                    );
                    break;

                default:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = ApiResponse<object>.ErrorResponse(
                        "An unexpected error occurred. Please try again later.",
                        500,
                        new List<string> { exception.Message }
                    );
                    break;
            }

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            var result = JsonSerializer.Serialize(response, jsonOptions);
            await context.Response.WriteAsync(result);
        }
    }
}
