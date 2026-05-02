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

                options.AddPolicy(Permissions.Users_Delete_Own, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_Delete_Own)));

                options.AddPolicy(Permissions.Users_AssignRole, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_AssignRole)));

                options.AddPolicy(Permissions.Users_RemoveRole, policy =>
                    policy.Requirements.Add(new PermissionRequirement(Permissions.Users_RemoveRole)));

                options.AddPolicy(Permissions.Roles_Read_All, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Roles_Read_All)));

                options.AddPolicy(Permissions.Roles_Create, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Roles_Create)));

                options.AddPolicy(Permissions.Roles_AssignPermission, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Roles_AssignPermission)));

                options.AddPolicy(Permissions.Permissions_Read_All, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Permissions_Read_All)));

                options.AddPolicy(Permissions.Roles_RemovePermission, policy =>
                   policy.Requirements.Add(new PermissionRequirement(Permissions.Roles_RemovePermission)));
            });

            return services;
        }
    }
}