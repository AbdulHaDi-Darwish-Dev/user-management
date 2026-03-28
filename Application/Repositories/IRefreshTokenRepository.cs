using Shared;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task<OutputResult<RefreshToken>> AddAsync(RefreshToken token);
        Task<OutputResult<RefreshToken>> GetByTokenAsync(Token token);
        Task<OutputResult<bool>> RevokeAsync(RefreshToken token);
    }
}