using Infrastructure.Services;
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
            services.AddSingleton<IPasswordHasher, Argon2Hasher>();
            services.AddSingleton<IJwtTokenService, JwtTokenService>();
            services.AddSingleton<ITokenHasher, TokenHasher>();
            services.AddSingleton<ICurrentUser, CurrentUser>();

            services.Configure<JwtOptions>(config.GetSection("Jwt"));

            return services;
        }
    }
}