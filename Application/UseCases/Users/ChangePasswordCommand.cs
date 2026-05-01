using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword)
        : IRequest<OutputResult<bool>>;
}