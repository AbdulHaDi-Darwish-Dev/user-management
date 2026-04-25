using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record RequestPasswordResetByOtpCommand(string Email)
        : IRequest<OutputResult<bool>>;
}