using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public enum TypeVerification { Otp, Token }

    public sealed record RequestPasswordResetCommand(string Email, TypeVerification TypeVerification)
        : IRequest<OutputResult<bool>>;
}