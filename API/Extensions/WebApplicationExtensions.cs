using API.Middleware;
using API.RateLimiting.Constants;

namespace API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UsePresentation(this WebApplication app)
        {
            app.UseHttpsRedirection();

            app.UseCorsPolicy();

            app.UseSlidingWindowRateLimiting();

            app.UseFixedWindowRateLimiting();

            app.UseSecurity();

            app.UseMiddleware<RequestLoggingMiddleware>();

            app.MapControllers();

            return app;
        }

        public static WebApplication UseSecurity(this WebApplication app)
        {
            app.UseAuthentication();
            app.UseAuthorization();

            return app;
        }
    }
}