using Shared;
using MediatR;

namespace Application.UseCases.Auth
{
    public enum ResendType { Token, Otp }

    public sealed record ResendEmailVerificationCommand(string Email, ResendType Type)
        : IRequest<OutputResult<bool>>;
}