using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public enum EmailChangeTypeVerification { Otp, Token }

    public sealed record RequestEmailChangeCommand(string CurrentPassword, string NewEmail, EmailChangeTypeVerification TypeVerification)
        : IRequest<OutputResult<bool>>;
}