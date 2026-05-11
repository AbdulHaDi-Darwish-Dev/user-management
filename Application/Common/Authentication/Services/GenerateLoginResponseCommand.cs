using MediatR;
using Domain.Entities;
using Application.DTOs;
using BuildingBlocks.Shared.Core;

namespace Application.Common.Authentication.Services;

public sealed record GenerateLoginResponseCommand(User User)
    : IRequest<OutputResult<LoginResponseDto>>;