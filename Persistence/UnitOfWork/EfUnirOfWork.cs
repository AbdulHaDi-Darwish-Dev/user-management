using Shared;
using Application.Repositories;

namespace Persistence.UnitOfWork
{
    public class EfUnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }
        public IPermissionRepository Permissions { get; }
        public IRefreshTokenRepository RefreshTokens { get; }

        public EfUnitOfWork(
            AppDbContext context,
            IUserRepository users,
            IRoleRepository roles,
            IPermissionRepository permissions,
            IRefreshTokenRepository refreshTokens)
        {
            _context = context;
            Users = users;
            Roles = roles;
            Permissions = permissions;
            RefreshTokens = refreshTokens;
        }

        public async Task<OutputResult<bool>> CommitAsync()
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return OutputResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                throw new PersistenceException(ex.Message);
            }
        }
    }
}