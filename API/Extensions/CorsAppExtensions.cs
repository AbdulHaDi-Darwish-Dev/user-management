namespace API.Extensions
{
    public static class CorsAppExtensions
    {
        public static WebApplication UseCorsPolicy(this WebApplication app)
        {
            app.UseCors("DefaultPolicy");

            return app;
        }
    }
}