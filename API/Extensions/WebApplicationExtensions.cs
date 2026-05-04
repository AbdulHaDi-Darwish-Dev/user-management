using API.Middleware;
using BuildingBlocks.Logging.Extensions;

namespace API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UsePresentation(this WebApplication app)
        {
            app.UseHttpsRedirection();

            app.UseCorsPolicy();

            app.UseSharedLogging(); // 🔥 أول شيء (Correlation + Context)

            app.UseMiddleware<RequestLoggingMiddleware>(); // 🔥 بعده مباشرة

            app.UseSlidingWindowRateLimiting();

            app.UseFixedWindowRateLimiting();

            app.UseSecurity();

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