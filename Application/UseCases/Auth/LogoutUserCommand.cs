using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed record LogoutUserCommand(string RefreshToken)
        : IRequest<OutputResult<bool>>;
}