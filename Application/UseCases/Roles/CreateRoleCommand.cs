using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Roles
{
    public sealed record CreateRoleCommand(string Name, int Level)
        : IRequest<OutputResult<bool>>;
}