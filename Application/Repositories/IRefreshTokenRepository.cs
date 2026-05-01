using BuildingBlocks.Shared.Core;
using Domain.Entities;
using System.Linq.Expressions;

namespace Application.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<OutputResult<ICollection<RefreshToken>>> GetActiveTokensAsync(Expression<Func<RefreshToken, bool>> filter);
        Task<OutputResult<RefreshToken>> AddAsync(RefreshToken token);
        Task<OutputResult<RefreshToken>> GetForLogoutAsync(Expression<Func<RefreshToken, bool>> filter);
        Task<OutputResult<RefreshToken>> GetAsync(Expression<Func<RefreshToken, bool>> filter);
        Task<OutputResult<bool>> RevokeAsync(RefreshToken token);
    }
}