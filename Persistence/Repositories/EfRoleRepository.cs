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

        public async Task<OutputResult<Role>> AddAsync(Role role)
        {
            try
            {
                if (role == null)
                    throw new PersistenceException("Role object can not to be null");

                await _context.Roles.AddAsync(role);

                return OutputResult<Role>.Ok(role);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException($"Error adding role: {appEx.Message}", appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException($"Error adding role: {ex.Message}");
            }
        }

        public async Task<OutputResult<bool>> ExistsAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var exists = await _context.Roles
                    .AnyAsync(filter);

                return OutputResult<bool>.Ok(exists);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error checking role existence: " + ex.Message);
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

        public async Task<OutputResult<Role>> GetRoleAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var role = await _context.Roles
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

        public async Task<OutputResult<Role>> GetForUpdateAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var role = await _context.Roles
                        .Include(r => r.RolePermissions)
                        .AsTracking()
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

        public async Task<OutputResult<Role>> GetForRemovePermissionAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var role = await _context.Roles
                        .Include(r => r.RolePermissions)
                        .AsTracking()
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

        public async Task<OutputResult<ICollection<Role>>> GetAllAsync(Expression<Func<Role, bool>> filter)
        {
            try
            {
                var roles = await _context.Roles
                    .Where(filter)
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

        public async Task<OutputResult<RoleLevel>> GetMinRoleLevelAsync()
        {
            try
            {
                var minLevel = await _context.Roles
                    .MinAsync(r => r.RoleLevel);

                return OutputResult<RoleLevel>.Ok(minLevel);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching role level minimum: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching role level minimum: " + ex.Message);
            }
        }
    }
}