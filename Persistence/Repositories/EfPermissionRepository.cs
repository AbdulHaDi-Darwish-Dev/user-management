using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static System.Net.WebRequestMethods;

namespace Persistence.Repositories
{
    public sealed class EfPermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;

        public EfPermissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OutputResult<ICollection<Permission>>> GetAllAsync()
        {
            try
            {
                var permissions = await _context.Permissions
                    .ToListAsync();

                if (permissions is not null && permissions.Count > 0)
                    return OutputResult<ICollection<Permission>>.Ok(permissions);

                else
                    return OutputResult<ICollection<Permission>>.Fail("Permissions not found", ErrorCodes.PermissionNotFound);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching all permissions: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching all permissions: " + ex.Message);
            }
        }

        public async Task<OutputResult<bool>> ExistsAsync(Expression<Func<Permission, bool>> filter)
        {
            try
            {
                var exists = await _context.Permissions
                    .AnyAsync(filter);

                return OutputResult<bool>.Ok(exists);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error checking permission existence: " + ex.Message);
            }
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
                    return OutputResult<Permission>.Fail("Role not found", ErrorCodes.NotFound);

                return OutputResult<Permission>.Ok(role);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching role by id: " + ex.Message);
            }
        }

        public async Task<OutputResult<ICollection<Permission>>> GetAllAsync(Expression<Func<Permission, bool>> filter)
        {
            try
            {
                var permissions = await _context.Permissions
                    .Where(filter)
                    .ToListAsync();

                return OutputResult<ICollection<Permission>>.Ok(permissions);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching all permissions: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching all permissions: " + ex.Message);
            }
        }

        public async Task<OutputResult<bool>> AddPermissionAsync(Permission permission)
        {
            try
            {
                if (permission == null)
                    throw new PersistenceException("Permission object can not to be null");

                await _context.Permissions.AddAsync(permission);

                return OutputResult<bool>.Ok(true);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException($"Error adding permission: {appEx.Message}", appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException($"Error adding permission: {ex.Message}");
            }
        }
    }
}