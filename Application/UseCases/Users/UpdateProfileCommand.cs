using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record UpdateProfileCommand(UpdateProfileData Data)
        : IRequest<OutputResult<bool>>;
}