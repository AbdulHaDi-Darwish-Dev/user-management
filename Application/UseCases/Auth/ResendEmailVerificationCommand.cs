using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public enum ResendType { Token, Otp }

    public sealed record ResendEmailVerificationCommand(string Email, ResendType Type)
        : IRequest<OutputResult<bool>>;
}