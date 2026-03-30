using Shared;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Application.Common.Interfaces;

namespace Infrastructure.Services
{
    public class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal User =>
            _httpContextAccessor.HttpContext?.User
            ?? throw new InfrastructureException("User is not authenticated", ErrorCodes.Unauthorized);

        public string UserId =>
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new InfrastructureException("UserId not found", ErrorCodes.Unauthorized);

        public IReadOnlyCollection<string> Permissions =>
            User.FindAll("Permission")
                .Select(c => c.Value)
                .Distinct()
                .ToList();

        public int RoleLevel
        {
            get
            {
                var claim = User.FindFirst("RoleLevel")?.Value;

                if (string.IsNullOrWhiteSpace(claim) || !int.TryParse(claim, out var level))
                    throw new InfrastructureException("RoleLevel not found or invalid", ErrorCodes.Unauthorized);

                return level;
            }
        }
    }
}