namespace Application.Common.Interfaces
{
    public interface ICurrentUser
    {
        string UserId { get; }
        int RoleLevel { get; }
    }
}