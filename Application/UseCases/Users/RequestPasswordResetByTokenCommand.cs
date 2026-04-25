using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record RequestPasswordResetByTokenCommand(string Email)
        : IRequest<OutputResult<bool>>;
}