using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;

namespace Persistence.Repositories
{
    public sealed class EfPermissionRepository : IPermissionRepository
    {
        private readonly AppDbContext _context;

        public EfPermissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<OutputResult<Permission>> AddAsync(Permission permission)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<bool>> DeleteAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<Permission>> GetByIdAsync(ID id)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<Permission>> GetByNameAsync(string permissionName)
        {
            throw new NotImplementedException();
        }

        public Task<OutputResult<Permission>> UpdateAsync(Permission permission)
        {
            throw new NotImplementedException();
        }
    }
}