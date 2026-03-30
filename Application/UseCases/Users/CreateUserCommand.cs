using Shared;
using MediatR;

namespace Application.UseCases.Users
{
    public sealed record CreateUserCommand(string Username, string Password, string RoleId) 
        : IRequest<OutputResult<bool>>;
}