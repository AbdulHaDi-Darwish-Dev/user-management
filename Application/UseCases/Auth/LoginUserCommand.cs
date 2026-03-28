using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Auth
{
    public sealed record LoginUserCommand(string Username, string Password)
        : IRequest<OutputResult<LoginResponseDto>>;
}