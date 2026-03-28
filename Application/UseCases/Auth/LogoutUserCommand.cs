using Shared;
using MediatR;

namespace Application.UseCases.Auth
{
    public sealed record LogoutUserCommand(string RefreshToken)
        : IRequest<OutputResult<bool>>;
}