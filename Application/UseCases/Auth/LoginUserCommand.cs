using MediatR;
using Application.DTOs;
using BuildingBlocks.Shared.Core;
using System.ComponentModel.DataAnnotations;

namespace Application.UseCases.Auth
{
    public sealed record LoginUserCommand(string Identifier, string Password)
        : IRequest<OutputResult<LoginResponseDto>>;
}