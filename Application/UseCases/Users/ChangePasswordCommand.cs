using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record ChangePasswordCommand(string CurrentPassword, string NewPassword)
        : IRequest<OutputResult<bool>>;
}