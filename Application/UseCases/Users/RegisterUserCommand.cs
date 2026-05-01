using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record RegisterUserCommand : IRequest<OutputResult<bool>>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public RegisterUserCommand(string username, string password, string email)
        {
            Username = username;
            Password = password;
            Email = email;
        }
    }
}