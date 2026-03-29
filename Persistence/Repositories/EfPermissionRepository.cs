using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public sealed class EfPermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;

        public EfPermissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<OutputResult<Permission>> AddAsync(Permission permission)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<bool>> DeleteAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public async Task<OutputResult<Permission>> GetAsync(Expression<Func<Permission, bool>> filter)
        {
            try
            {
                var role = await _context.Permissions
                        .Include(p => p.RolePermissions)
                            .ThenInclude(rp => rp.Role)
                    .FirstOrDefaultAsync(filter);

                if (role is null)
                    return OutputResult<Permission>.Fail("Role not found", ErrorCodes.RoleNotFound);

                return OutputResult<Permission>.Ok(role);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching role by id: " + ex.Message);
            }
        }

        public Task<OutputResult<Permission>> GetByIdAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<Permission>> UpdateAsync(Permission permission)
        {
            throw new NotImplementedException();
        }
    }
}