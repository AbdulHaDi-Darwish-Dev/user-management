using BuildingBlocks.Shared.Core;
using Domain.ValueObjects;
using Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public sealed class EfRolePermissionsRepository : IRolePermissionsRepository
    {
        private readonly AppDbContext _context;

        public EfRolePermissionsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OutputResult<bool>> RemoveAsync(ID roleId, ID permissionId)
        {
            try
            {
                var rolePermission = await _context.RolePermissions
                    .FirstOrDefaultAsync(x =>
                        x.RoleId == roleId &&
                        x.PermissionId == permissionId);

                if (rolePermission is null)
                    return OutputResult<bool>.Ok(false);

                _context.RolePermissions.Remove(rolePermission);

                return OutputResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error removing permission from role: " + ex.Message);
            }
        }
    }
}