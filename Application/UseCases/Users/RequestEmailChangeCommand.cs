using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record RequestEmailChangeCommand(
        string CurrentPassword, string NewEmail, EmailChangeVerificationType TypeVerification)
        : IRequest<OutputResult<bool>>;
}