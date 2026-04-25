using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record ResetPasswordByOtpCommand(string Email, string Otp, string NewPassword)
        : IRequest<OutputResult<bool>>;
}