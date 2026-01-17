namespace SharedBlocks.Shared.Core.Exceptions
{
    public abstract class BaseException : Exception
    {
        public int StatusCode { get; }
        public List<string> Errors { get; }

        protected BaseException(string message, int statusCode, List<string>? errors = null) 
            : base(message)
        {
            StatusCode = statusCode;
            Errors = errors ?? new List<string>();
        }
    }

    public class NotFoundException : BaseException
    {
        public NotFoundException(string message = "Resource not found") 
            : base(message, 404)
        {
        }
    }

    public class BadRequestException : BaseException
    {
        public BadRequestException(string message, List<string>? errors = null) 
            : base(message, 400, errors)
        {
        }
    }

    public class ValidationException : BaseException
    {
        public ValidationException(List<string> errors, string message = "Validation failed") 
            : base(message, 422, errors)
        {
        }
    }

    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Unauthorized access") 
            : base(message, 401)
        {
        }
    }

    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "Access forbidden") 
            : base(message, 403)
        {
        }
    }

    public class ConflictException : BaseException
    {
        public ConflictException(string message = "Resource conflict") 
            : base(message, 409)
        {
        }
    }

    public class InternalServerException : BaseException
    {
        public InternalServerException(string message = "Internal server error", List<string>? errors = null) 
            : base(message, 500, errors)
        {
        }
    }
}
