using Shared;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Repositories
{
    public interface IPermissionRepository
    {
        Task<OutputResult<Permission>> GetByIdAsync(ID id);

        Task<OutputResult<Permission>> GetByNameAsync(string permissionName);

        Task<OutputResult<Permission>> AddAsync(Permission permission);

        Task<OutputResult<Permission>> UpdateAsync(Permission permission);

        Task<OutputResult<bool>> DeleteAsync(ID id);
    }
}