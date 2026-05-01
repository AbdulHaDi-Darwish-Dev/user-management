using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;
using BuildingBlocks.Shared.Core;

namespace Application.Repositories
{
    public interface IRoleRepository
    {
        Task<OutputResult<Role>> AddAsync(Role role);

        Task<OutputResult<ICollection<Role>>> GetAllAsync();

        Task<OutputResult<ICollection<Role>>> GetAllAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<Role>> GetAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<Role>> GetRoleAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<RoleLevel>> GetMinRoleLevelAsync();

        Task<OutputResult<bool>> ExistsAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<Role>> GetForUpdateAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<Role>> GetForRemovePermissionAsync(Expression<Func<Role, bool>> filter);
    }
}