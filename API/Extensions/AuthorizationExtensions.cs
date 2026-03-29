using Application.Authorization;

namespace API.Extensions
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(Permissions.Users_Read_All, policy =>
                    policy.RequireClaim("Permission", Permissions.Users_Read_All));

                options.AddPolicy(Permissions.Users_Read_Own, policy =>
                    policy.RequireClaim("Permission", Permissions.Users_Read_Own));

                options.AddPolicy(Permissions.Users_Create, policy =>
                    policy.RequireClaim("Permission", Permissions.Users_Create));

                options.AddPolicy(Permissions.Users_Update_Own, policy =>
                    policy.RequireClaim("Permission", Permissions.Users_Update_Own));

                options.AddPolicy(Permissions.Users_Delete, policy =>
                    policy.RequireClaim("Permission", Permissions.Users_Delete));

                options.AddPolicy(Permissions.Roles_Read_All, policy =>
                   policy.RequireClaim("Permission", Permissions.Roles_Read_All));
            });

            return services;
        }
    }
}