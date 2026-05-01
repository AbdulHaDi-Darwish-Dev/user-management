using API.Attributes;
using Application.Common.Interfaces;
using BuildingBlocks.Shared.Contracts;

namespace API.Middleware
{
    public class SlidingWindowRateLimitMiddleware
    {
        private readonly RequestDelegate _next;

        public SlidingWindowRateLimitMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ISlidingRateLimitService rateLimit)
        {
            var endpoint = context.GetEndpoint();
            var attribute = endpoint?.Metadata.GetMetadata<SlidingWindowRateLimitAttribute>();

            if (attribute == null)
            {
                await _next(context);
                return;
            }

            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var key = $"rl:{endpoint.DisplayName}:{ip}";

            var allowed = await rateLimit.IsAllowedAsync(
                key,
                attribute.Limit,
                attribute.Window
            );

            if (!allowed)
            {
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.ContentType = "application/json";

                var response = ApiResponse<object>.Fail(
                    "Too many requests. Please try again later.",
                    "RATE_LIMIT_EXCEEDED"
                );

                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            await _next(context);
        }
    }
}