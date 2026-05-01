using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record RequestDeleteOwnAccountCommand()
        : IRequest<OutputResult<bool>>;
}