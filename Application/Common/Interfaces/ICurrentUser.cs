namespace Application.Common.Interfaces
{
    public interface ICurrentUser
    {
        string UserId { get; }

        IReadOnlyCollection<string> Permissions { get; }

        int RoleLevel { get; }
    }
}