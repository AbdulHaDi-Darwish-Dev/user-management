using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;

namespace Application.Repositories
{
    public interface IPermissionRepository
    {
        Task<OutputResult<Permission>> GetByIdAsync(ID id);

        Task<OutputResult<Permission>> GetAsync(Expression<Func<Permission, bool>> filter);

        Task<OutputResult<Permission>> AddAsync(Permission permission);

        Task<OutputResult<Permission>> UpdateAsync(Permission permission);

        Task<OutputResult<bool>> DeleteAsync(ID id);
    }
}