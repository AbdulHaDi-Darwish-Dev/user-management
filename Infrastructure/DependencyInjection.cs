using StackExchange.Redis;
using Infrastructure.Services;
using Application.UseCases.Users;
using Application.Services.Security;
using Application.Common.Interfaces;
using Infrastructure.Services.Security;
using Infrastructure.Authentication.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Application.Services;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Password & JWT
            services.AddSingleton<IPasswordHasher, Argon2Hasher>();
            services.AddSingleton<IJwtTokenService, JwtTokenService>();
            services.AddSingleton<ITokenHasher, TokenHasher>();

            // Permission & User
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICurrentUser, CurrentUser>();

            // Redis Cache Service
            services.AddSingleton<ICacheService, RedisCacheService>();

            // JwtOptions
            services.Configure<JwtOptions>(config.GetSection("Jwt"));

            // MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(typeof(GetUserQueryHandler).Assembly);
            });

            // Redis Connection
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configuration = config["Redis:ConnectionString"];

                var options = ConfigurationOptions.Parse(configuration);

                // Retry إذا Redis غير متاح مؤقتًا
                options.AbortOnConnectFail = false;

                // SSL حسب ما في الـ config (لو موجود)
                if (bool.TryParse(config["Redis:UseSsl"], out var useSsl))
                {
                    options.Ssl = useSsl;
                }

                // Timeout و Pooling اختياري لتحسين الأداء
                options.ConnectRetry = 5;
                options.ConnectTimeout = 5000;

                return ConnectionMultiplexer.Connect(options);
            });

            return services;
        }
    }
}