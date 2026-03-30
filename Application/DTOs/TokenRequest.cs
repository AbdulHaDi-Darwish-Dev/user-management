namespace Application.DTOs
{
    public sealed record TokenRequest(string UserId, IReadOnlyCollection<string> Permissions, int RoleLevel);
}