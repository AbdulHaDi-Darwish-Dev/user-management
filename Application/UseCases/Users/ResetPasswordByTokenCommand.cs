using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record ResetPasswordByTokenCommand(string Token, string NewPassword)
        : IRequest<OutputResult<bool>>;
}