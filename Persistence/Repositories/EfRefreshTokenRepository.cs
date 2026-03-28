using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories
{
    public sealed class EfRefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public EfRefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OutputResult<RefreshToken>> AddAsync(RefreshToken token)
        {
            try
            {
                if (token == null)
                    throw new PersistenceException("Token object can not to be null");

                await _context.RefreshTokens.AddAsync(token);

                return OutputResult<RefreshToken>.Ok(token);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to add refresh token {ex.Message}");
            }
        }

        public async Task<OutputResult<RefreshToken>> GetByTokenAsync(Token token)
        {
            try
            {
                var refreshToken = await _context.RefreshTokens
                    .Include(rt => rt.User)
                        .ThenInclude(u => u.Role)
                    .FirstOrDefaultAsync(rt => rt.Token == token);

                if (refreshToken == null)
                    return OutputResult<RefreshToken>.Fail("Refresh token not found", ErrorCodes.RefreshTokenNotFound);

                return OutputResult<RefreshToken>.Ok(refreshToken);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to get refresh token {ex.Message}");
            }
        }

        public async Task<OutputResult<bool>> RevokeAsync(RefreshToken token)
        {
            try
            {
                if (token == null)
                    throw new PersistenceException("Token object can not to be null");

                token.Revoke();

                await _context.RefreshTokens
                    .Where(rt => rt.Id == token.Id)
                    .ExecuteUpdateAsync(s => s
                      .SetProperty(t => t.IsRevoked, true));

                return OutputResult<bool>.Ok(true);
            }
            catch (Exception ex)
            {
                throw new PersistenceException($"Failed to revoke refresh token {ex.Message}");
            }
        }
    }
}