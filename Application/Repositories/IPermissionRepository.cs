using BuildingBlocks.Shared.Core;
using Domain.Entities;
using System.Linq.Expressions;

namespace Application.Repositories
{
    public interface IPermissionRepository
    {
        Task<OutputResult<ICollection<Permission>>> GetAllAsync();

        Task<OutputResult<ICollection<Permission>>> GetAllAsync(Expression<Func<Permission, bool>> filter);

        Task<OutputResult<bool>> ExistsAsync(Expression<Func<Permission, bool>> filter);

        Task<OutputResult<Permission>> GetAsync(Expression<Func<Permission, bool>> filter);
    }
}