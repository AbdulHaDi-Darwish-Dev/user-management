namespace Application.Common.Interfaces
{
    public interface ICurrentUser
    {
        string UserId { get; }
        string Role { get; }
    }
}