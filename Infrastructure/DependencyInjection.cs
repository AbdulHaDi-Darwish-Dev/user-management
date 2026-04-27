using Resend;
using StackExchange.Redis;
using Application.Services;
using Infrastructure.Email;
using Infrastructure.Services;
using Application.UseCases.Users;
using Application.Common.Interfaces;
using Application.Services.Security;
using Infrastructure.Services.Security;
using Infrastructure.Authentication.Jwt;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
                cfg.RegisterServicesFromAssemblies(typeof(GetUserHandler).Assembly);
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

            services.AddScoped<ISecurityCodeService, SecurityCodeService>();
            services.AddScoped<IEmailService, ResendEmailService>();

            services.AddOptions();
            services.AddHttpClient<ResendClient>();
            services.Configure<ResendClientOptions>(o =>
            {
                o.ApiToken = config["Resend:ApiKey"]!;
            });
            services.AddTransient<IResend, ResendClient>();
            services.Configure<ResendOptions>(config.GetSection("Resend"));


            return services;
        }
    }
}