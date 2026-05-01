using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public enum EmailChangeTypeVerification { Otp, Token }

    public sealed record RequestEmailChangeCommand(string CurrentPassword, string NewEmail, EmailChangeTypeVerification TypeVerification)
        : IRequest<OutputResult<bool>>;
}