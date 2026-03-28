using Shared;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Repositories
{
    public interface IRoleRepository
    {
        Task<OutputResult<ICollection<Role>>> GetAllAsync();

        Task<OutputResult<Role>> GetByIdAsync(ID id);

        Task<OutputResult<Role>> GetByNameAsync(RoleName roleName);

        Task<OutputResult<Role>> AddAsync(Role role);

        Task<OutputResult<Role>> UpdateAsync(Role role);

        Task<OutputResult<bool>> DeleteAsync(ID id);

        Task<OutputResult<bool>> ExistsByIdAsync(ID id);
    }
}