using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record UpdateProfileCommand(UpdateProfileData Data)
        : IRequest<OutputResult<bool>>;
}