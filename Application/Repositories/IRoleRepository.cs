using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;

namespace Application.Repositories
{
    public interface IRoleRepository
    {
        Task<OutputResult<ICollection<Role>>> GetAllAsync();

        Task<OutputResult<Role>> GetAsync(Expression<Func<Role, bool>> filter);

        Task<OutputResult<Role>> AddAsync(Role role);

        Task<OutputResult<Role>> UpdateAsync(Role role);

        Task<OutputResult<bool>> DeleteAsync(ID id);

        Task<OutputResult<bool>> ExistsByIdAsync(ID id);
    }
}