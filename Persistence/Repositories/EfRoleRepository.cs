using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public sealed class EfRoleRepository : IRoleRepository
    {
        private readonly AppDbContext _context;

        public EfRoleRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<OutputResult<Role>> AddAsync(Role role)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<bool>> DeleteAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public async Task<OutputResult<bool>> ExistsByIdAsync(ID id)
        {
            try
            {
                var exists = await _context.Roles
                    .AnyAsync(r => r.Id == id);

                return OutputResult<bool>.Ok(exists);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Error checking existence by Id: {ex.Message}");
            }
        }

        public async Task<OutputResult<ICollection<Role>>> GetAllAsync()
        {
            try
            {
                var roles = await _context.Roles
                    .Include(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                    .ToListAsync();

                if (roles is not null && roles.Count > 0)
                    return OutputResult<ICollection<Role>>.Ok(roles);

                else
                    return OutputResult<ICollection<Role>>.Fail("Roles not found", ErrorCodes.RoleNotFound);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching all roles: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching all roles: " + ex.Message);
            }
        }

        public async Task<OutputResult<Role>> GetAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var role = await _context.Roles
                        .Include(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(filter);

                if (role is null)
                    return OutputResult<Role>.Fail("Role not found", ErrorCodes.RoleNotFound);

                return OutputResult<Role>.Ok(role);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching role by filter: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching role by id: " + ex.Message);
            }
        }

        public Task<OutputResult<Role>> UpdateAsync(Role role)
        {
            throw new NotImplementedException();
        }
    }
}