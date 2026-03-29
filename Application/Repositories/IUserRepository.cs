using Shared;
using Domain.Entities;
using Domain.ValueObjects;
using System.Linq.Expressions;

namespace Application.Repositories
{
    public interface IUserRepository
    {
        Task<OutputResult<ICollection<User>>> GetAllAsync();

        Task<OutputResult<User>> GetAsync(Expression<Func<User, bool>> filter);

        Task<OutputResult<User>> AddAsync(User user);

        Task<OutputResult<User>> UpdateAsync(User user);

        Task<OutputResult<bool>> DeleteAsync(ID id);

        Task<OutputResult<bool>> ExistsAsync(Expression<Func<User, bool>> filter);
    }
}