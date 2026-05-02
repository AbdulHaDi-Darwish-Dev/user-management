using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using BuildingBlocks.Shared.Core;

namespace Application.Repositories
{
    public interface IUserRepository
    {
        Task<OutputResult<ICollection<User>>> GetAllAsync();

        Task<OutputResult<User>> GetTrackingWithoutRolesAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> GetUserForResetPasswordAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> GetUserForChangeEmailAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> GetUserForChangePasswordAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<ICollection<ID>>> GetUserIdsByRoleIdAsync(ID roleId);

        Task<OutputResult<User>> GetAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> GetWithoutRolesAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> GetTrackingUserWithUserRolesAsync(ID userId);

        Task<OutputResult<User>> GetUserWithRolesForRemoveAsync(ID userId);

        Task<OutputResult<ICollection<string>>> GetUserPermissionsAsync(ID userId);

        Task<OutputResult<ICollection<ID>>> GetUserRoleIdsAsync(ID userId);

        Task<OutputResult<User>> AddAsync(User user);

        Task<OutputResult<User>> UpdateAsync(User user);

        Task<OutputResult<bool>> DeleteAsync(ID id);

        Task<OutputResult<bool>> ExistsAsync(Expression<Func<User, bool>> filter);
    }
}