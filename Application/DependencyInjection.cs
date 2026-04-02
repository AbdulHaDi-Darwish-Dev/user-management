using Application.UseCases.Auth;
using Application.UseCases.Roles;
using Application.UseCases.Users;
using Application.Services.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateUserCommandHandler>();
            services.AddScoped<GetRolesQueryHandler>();
            services.AddScoped<LoginUserCommandHandler>();
            services.AddScoped<RefreshTokenCommandHandler>();
            services.AddScoped<LogoutUserCommandHandler>();
            services.AddScoped<GetAllUsersQueryHandler>();

            services.AddScoped<IAuthorizationHandler, PermissionHandler>();

            return services;
        }
    }
}