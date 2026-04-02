using Application.Authorization;
using Application.Common.Authorization;

namespace API.Extensions
{
    public static class AuthorizationExtensions
    {
        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(Permissions.Users_Read_All, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Read_All)));

                options.AddPolicy(Permissions.Users_Read_Own, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Read_Own)));

                options.AddPolicy(Permissions.Users_Create, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Create)));

                options.AddPolicy(Permissions.Users_Update_Own, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Update_Own)));

                options.AddPolicy(Permissions.Users_Delete, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Delete)));

                options.AddPolicy(Permissions.Roles_Read_All, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Roles_Read_All)));
            });

            return services;
        }
    }
}