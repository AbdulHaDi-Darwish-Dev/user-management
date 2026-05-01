using Domain.ValueObjects;
using BuildingBlocks.Shared.Core;

namespace Application.Repositories
{
    public interface IRolePermissionsRepository
    {
        Task<OutputResult<bool>> RemoveAsync(ID roleId, ID permissionId);
    }
}