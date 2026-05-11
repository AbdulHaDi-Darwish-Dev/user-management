using MediatR;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Users
{
    public sealed record RegisterUserCommand : IRequest<OutputResult<bool>>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public bool IsExternalUser { get; set; } = false;

        public RegisterUserCommand(string username, string password, string email, bool isExternalUser = false)
        {
            Email = email;
            Username = username;
            Password = password;
            IsExternalUser = isExternalUser;
        }
    }
}