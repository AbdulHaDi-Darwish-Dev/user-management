using Shared;
using MediatR;

namespace Application.UseCases.Roles
{
    public sealed record CreateRoleCommand(string Name, int Level)
        : IRequest<OutputResult<bool>>;
}