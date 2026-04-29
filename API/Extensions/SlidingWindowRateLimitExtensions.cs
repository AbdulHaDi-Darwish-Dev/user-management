using API.Middleware;
using Infrastructure.Services;
using Application.Common.Interfaces;

namespace API.Extensions
{
    public static class SlidingWindowRateLimitExtensions
    {
        public static IServiceCollection AddSlidingWindowRateLimiting(this IServiceCollection services)
        {
            services.AddSingleton<ISlidingRateLimitService, SlidingRateLimitService>();
            return services;
        }

        public static IApplicationBuilder UseSlidingWindowRateLimiting(this IApplicationBuilder app)
        {
            return app.UseMiddleware<SlidingWindowRateLimitMiddleware>();
        }
    }
}