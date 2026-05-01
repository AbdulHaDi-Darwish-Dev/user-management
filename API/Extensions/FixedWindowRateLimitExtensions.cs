using API.RateLimiting.Policies;
using BuildingBlocks.Shared.Contracts;

namespace API.Extensions
{
    public static class FixedWindowRateLimitExtensions
    {
        public static IServiceCollection AddFixedWindowRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                FixedWindowPolicies.Configure(options);

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.ContentType = "application/json";

                    var response = ApiResponse<object>.Fail(
                        "Too many requests. Please try again later.",
                        "RATE_LIMIT_EXCEEDED"
                    );

                    await context.HttpContext.Response.WriteAsJsonAsync(response, token);
                };
            });

            return services;
        }

        public static IApplicationBuilder UseFixedWindowRateLimiting(this IApplicationBuilder app)
        {
            return app.UseRateLimiter();
        }
    }
}