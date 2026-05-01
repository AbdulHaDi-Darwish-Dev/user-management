using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record AssignRoleToUserCommand : IRequest<OutputResult<bool>>
    {
        public string UserId { get; set; }
        public List<string> RoleIds { get; set; } = new();

        // Constructor لدعم إضافة واحدة أو أكثر

        public AssignRoleToUserCommand(string userId, string RoleId)
        {
            UserId = userId;
            RoleIds.Add(RoleId);
        }

        public AssignRoleToUserCommand(string userId, List<string> RoleIds)
        {
            UserId = userId;
            this.RoleIds = RoleIds ?? new List<string>();
        }
    }
}