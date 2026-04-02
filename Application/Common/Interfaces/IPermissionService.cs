namespace Application.Common.Interfaces
{
    public interface IPermissionService
    {
        Task<IReadOnlyCollection<string>> GetPermissionsAsync(string userId);
    }
}