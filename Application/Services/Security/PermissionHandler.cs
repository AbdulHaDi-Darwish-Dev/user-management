using Application.Common.Interfaces;
using Application.Common.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Application.Services.Security
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IPermissionService _permissionService;

        public PermissionHandler(ICurrentUser currentUser, IPermissionService permissionService)
        {
            _currentUser = currentUser;
            _permissionService = permissionService;
        }

        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            try
            {
                var userId = _currentUser.UserId;

                var permissions = await _permissionService.GetPermissionsAsync(userId);

                if (permissions.Contains(requirement.Permission))
                {
                    context.Succeed(requirement);
                }
            }
            catch (Exception)
            {
                context.Fail();
            }
        }
    }
}