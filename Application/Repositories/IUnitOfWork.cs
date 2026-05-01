using BuildingBlocks.Shared.Core;

namespace Application.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        IPermissionRepository Permissions { get; }
        IRolePermissionsRepository RolePermissions { get; }
        IRefreshTokenRepository RefreshTokens { get; }

        Task<OutputResult<bool>> CommitAsync();
    }
}