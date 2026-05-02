using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public sealed class EfUserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public EfUserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OutputResult<User>> AddAsync(User user)
        {
            try
            {
                if (user == null)
                    throw new PersistenceException("User object can not to be null");

                await _context.Users.AddAsync(user);

                return OutputResult<User>.Ok(user);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException($"Error adding user: {appEx.Message}", appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException($"Error adding user: {ex.Message}");
            }
        }

        public Task<OutputResult<bool>> DeleteAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public async Task<OutputResult<bool>> ExistsAsync(Expression<Func<User, bool>> filter)
        {
            try
            {
                var exists = await _context.Users
                    .IgnoreQueryFilters()
                    .AnyAsync(filter);

                return OutputResult<bool>.Ok(exists);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error checking username existence: " + ex.Message);
            }
        }

        public async Task<OutputResult<ICollection<User>>> GetAllAsync()
        {
            try
            {
                var users = await _context.Users
                     .Include(u => u.UserRoles)
                        .ThenInclude(u => u.Role)
                     .ToListAsync();

                if (users is not null && users.Count > 0)
                    return OutputResult<ICollection<User>>.Ok(users);

                else
                    return OutputResult<ICollection<User>>.Fail("Users not found", ErrorCodes.NotFound);
            }
            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching all users: " + ex.Message);
            }
        }

        public async Task<OutputResult<User>> GetAsync(Expression<Func<User, bool>> filter)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(u => u.Role)
                             .ThenInclude(u => u.RolePermissions)
                                .ThenInclude(u => u.Permission)
                    .FirstOrDefaultAsync(filter);

                if (user == null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve user {ex.Message}");
            }
        }

        public async Task<OutputResult<ICollection<ID>>> GetUserIdsByRoleIdAsync(ID roleId)
        {
            try
            {
                var userIds = await _context.UserRoles
                    .Where(ur => ur.RoleId == roleId)
                    .Select(ur => ur.UserId)
                    .ToListAsync();

                if (userIds == null || userIds.Count == 0)
                    return OutputResult<ICollection<ID>>.Ok(new List<ID>());

                return OutputResult<ICollection<ID>>.Ok(userIds);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve users IDs {ex.Message}");
            }
        }

        public async Task<OutputResult<ICollection<string>>> GetUserPermissionsAsync(ID userId)
        {
            try
            {
                var permissions = await _context.Users
                    .Where(u => u.Id == userId)
                    .SelectMany(u => u.UserRoles)
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.PermissionName.Value)
                    .Distinct()
                    .ToListAsync();

                return OutputResult<ICollection<string>>.Ok(permissions);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to fetch user permissions {ex.Message}");
            }
        }

        public async Task<OutputResult<ICollection<ID>>> GetUserRoleIdsAsync(ID userId)
        {
            try
            {
                var roleIds = await _context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => u.UserRoles.Select(ur => ur.Role.Id)
                    .ToList())
                    .FirstOrDefaultAsync();

                return OutputResult<ICollection<ID>>.Ok(roleIds);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve roleIds {ex.Message}");
            }
        }

        public async Task<OutputResult<User>> GetTrackingUserWithUserRolesAsync(ID userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .AsTracking()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user is null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching user by filter: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching user by id: " + ex.Message);
            }
        }

        public async Task<OutputResult<User>> GetUserWithRolesForRemoveAsync(ID userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                     .ThenInclude(ur => ur.Role)
                    .AsTracking()
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user is null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }

            catch (AppException appEx)
            {
                throw new PersistenceException("Error fetching user by filter: " + appEx.Message, appEx.ErrorCode);
            }

            catch (Exception ex)
            {
                throw new PersistenceException("Error fetching user by id: " + ex.Message);
            }
        }

        public async Task<OutputResult<User>> GetTrackingWithoutRolesAsync(Expression<Func<User, bool>> filter)
        {
            try
            {
                var user = await _context.Users
                    .AsTracking()
                    .FirstOrDefaultAsync(filter);

                if (user == null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve user {ex.Message}");
            }
        }

        public Task<OutputResult<User>> UpdateAsync(User user)
        {
            throw new NotImplementedException();
        }

        public async Task<OutputResult<User>> GetWithoutRolesAsync(Expression<Func<User, bool>> filter)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(filter);

                if (user == null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve user {ex.Message}");
            }
        }

        public async Task<OutputResult<User>> GetUserForResetPasswordAsync(Expression<Func<User, bool>> filter)
        {
            try
            {
                var user = await _context.Users
                    .AsTracking()
                    .FirstOrDefaultAsync(filter);

                if (user == null)
                    return OutputResult<User>.Fail("User not found", ErrorCodes.NotFound);

                return OutputResult<User>.Ok(user);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to retrieve user {ex.Message}");
            }
        }

        public async Task<OutputResult<User>> GetUserForChangePasswordAsync(Expression<Func<User, bool>> filter)
            => await GetUserForResetPasswordAsync(filter);

        public async Task<OutputResult<User>> GetUserForChangeEmailAsync(Expression<Func<User, bool>> filter)
            => await GetUserForResetPasswordAsync(filter);
    }
}