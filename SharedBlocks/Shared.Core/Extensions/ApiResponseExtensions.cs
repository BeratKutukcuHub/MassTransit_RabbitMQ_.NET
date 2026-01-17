using Microsoft.AspNetCore.Mvc;
using SharedBlocks.Shared.Values;

namespace SharedBlocks.Shared.Core.Extensions
{
    public static class ApiResponseExtensions
    {
        public static IActionResult ToActionResult<T>(this ApiResponse<T> response)
        {
            return new ObjectResult(response)
            {
                StatusCode = response.StatusCode
            };
        }

        public static IActionResult ToActionResult(this ApiResponse response)
        {
            return new ObjectResult(response)
            {
                StatusCode = response.StatusCode
            };
        }

        // Success responses
        public static IActionResult Ok<T>(this ControllerBase controller, T data, string message = "Operation successful")
        {
            return ApiResponse<T>.SuccessResponse(data, message, 200).ToActionResult();
        }

        public static IActionResult Created<T>(this ControllerBase controller, T data, string message = "Resource created successfully")
        {
            return ApiResponse<T>.CreatedResponse(data, message).ToActionResult();
        }

        public static IActionResult NoContent(this ControllerBase controller, string message = "Operation completed successfully")
        {
            return ApiResponse.SuccessResult(message, 204).ToActionResult();
        }

        // Error responses
        public static IActionResult NotFound(this ControllerBase controller, string message = "Resource not found")
        {
            return ApiResponse<object>.NotFoundResponse(message).ToActionResult();
        }

        public static IActionResult BadRequest(this ControllerBase controller, string message, List<string>? errors = null)
        {
            return ApiResponse<object>.ErrorResponse(message, 400, errors).ToActionResult();
        }

        public static IActionResult Unauthorized(this ControllerBase controller, string message = "Unauthorized access")
        {
            return ApiResponse<object>.UnauthorizedResponse(message).ToActionResult();
        }

        public static IActionResult Forbidden(this ControllerBase controller, string message = "Access forbidden")
        {
            return ApiResponse<object>.ForbiddenResponse(message).ToActionResult();
        }

        public static IActionResult ValidationError(this ControllerBase controller, List<string> errors, string message = "Validation failed")
        {
            return ApiResponse<object>.ValidationErrorResponse(errors, message).ToActionResult();
        }

        public static IActionResult InternalServerError(this ControllerBase controller, string message = "Internal server error")
        {
            return ApiResponse<object>.ErrorResponse(message, 500).ToActionResult();
        }
    }
}
