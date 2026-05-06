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

            app.UseSecurity();

            app.UseSharedLogging(); // 🔥 أول شيء (Correlation + Context)
            app.UseMiddleware<RequestLoggingMiddleware>(); // 🔥 بعده مباشرة

            app.UseSlidingWindowRateLimiting();
            app.UseFixedWindowRateLimiting();

            app.MapHealthChecks("/health");
            app.MapPrometheusScrapingEndpoint("/metrics");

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