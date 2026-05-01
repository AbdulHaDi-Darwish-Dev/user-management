using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record ResetPasswordByTokenCommand(string Token, string NewPassword)
        : IRequest<OutputResult<bool>>;
}