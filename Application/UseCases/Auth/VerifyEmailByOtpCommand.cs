using Shared;
using MediatR;

namespace Application.UseCases.Auth
{
    public sealed record VerifyEmailByOtpCommand(string Email, string Code)
        : IRequest<OutputResult<bool>>;
}