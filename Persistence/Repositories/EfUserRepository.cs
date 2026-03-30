using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using Application.Repositories;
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
                    return OutputResult<ICollection<User>>.Fail("Users not found", ErrorCodes.UserNotFound);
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
                    return OutputResult<User>.Fail("User not found", ErrorCodes.UserNotFound);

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
    }
}