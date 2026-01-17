using Microsoft.AspNetCore.Http;

namespace SharedBlocks.Shared.Queue
{
    public static class HttpContextAccesorStatic
    {
        public static IHttpContextAccessor Accesor { get; set; }
    }

}