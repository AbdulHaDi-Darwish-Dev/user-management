using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed class RemoveRoleFromUserCommand : IRequest<OutputResult<bool>>
    {
        public string UserId { get; set; }
        public List<string> RoleIds { get; set; } = new();

        // Constructor لدعم حذف واحدة أو أكثر

        public RemoveRoleFromUserCommand(string userId, string roleId)
        {
            UserId = userId;
            RoleIds.Add(roleId);
        }

        public RemoveRoleFromUserCommand(string userId, List<string> roleIds)
        {
            UserId = userId;
            RoleIds = roleIds ?? new List<string>();
        }
    }
}