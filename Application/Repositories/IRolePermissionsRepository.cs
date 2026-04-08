using Shared;
using Domain.ValueObjects;

namespace Application.Repositories
{
    public interface IRolePermissionsRepository
    {
        Task<OutputResult<bool>> RemoveAsync(ID roleId, ID permissionId);
    }
}