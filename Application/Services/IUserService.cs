namespace Application.Services
{
    public interface IUserService
    {
        Task<List<string>> GetUserRoleIdsAsync(string userId);
    }
}