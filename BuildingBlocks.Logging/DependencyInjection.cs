using Serilog;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Logging;

public static class DependencyInjection
{
    public static WebApplicationBuilder AddSharedLogging(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();

        builder.Host.UseSerilog((context, services, configuration) =>
        {
            configuration
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Error)
                .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Error)
                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Error)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Application", "UserManagement")
                .WriteTo.Console()
                .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
                .WriteTo.Seq("http://localhost:5341");
        });

        return builder;
    }
}