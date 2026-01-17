using Microsoft.AspNetCore.Builder;
using SharedBlocks.Shared.Core.Middleware;

namespace SharedBlocks.Shared.Core.Extensions
{
    public static class ExceptionHandlerExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionHandler>();
        }
    }
}
