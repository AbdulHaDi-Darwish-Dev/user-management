using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public enum EmailChangeVerificationType { Otp, Token }

    public sealed record ConfirmEmailChangeCommand(EmailChangeVerificationType Type, string Value)
        : IRequest<OutputResult<bool>>;
}