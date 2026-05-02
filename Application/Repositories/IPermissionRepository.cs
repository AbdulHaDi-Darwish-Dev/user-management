using Domain.Entities;
using System.Linq.Expressions;
using BuildingBlocks.Shared.Core;

namespace Application.Repositories
{
    public interface IPermissionRepository
    {
        Task<OutputResult<ICollection<Permission>>> GetAllAsync();

        Task<OutputResult<bool>> AddPermissionAsync(Permission permission);

        Task<OutputResult<ICollection<Permission>>> GetAllAsync(Expression<Func<Permission, bool>> filter);

        Task<OutputResult<bool>> ExistsAsync(Expression<Func<Permission, bool>> filter);

        Task<OutputResult<Permission>> GetAsync(Expression<Func<Permission, bool>> filter);
    }
}