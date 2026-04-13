using Shared;
using MediatR;
using Application.DTOs;

namespace Application.UseCases.Auth
{
    public sealed record LoginUserCommand(string Identifier, string Password)
        : IRequest<OutputResult<LoginResponseDto>>;
}