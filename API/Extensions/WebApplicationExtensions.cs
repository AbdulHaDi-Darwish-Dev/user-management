namespace API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UsePresentation(this WebApplication app)
        {
            app.UseHttpsRedirection();

            app.UseCorsPolicy();

            app.UseRateLimiting();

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