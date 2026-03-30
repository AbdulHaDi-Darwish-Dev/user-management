using Shared;
using MediatR;
using System.Data;
using Domain.Entities;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;

namespace Application.UseCases.Auth
{
    public sealed class LoginUserCommandHandler
        : BaseHandler<LoginUserCommand, LoginResponseDto>,
          IRequestHandler<LoginUserCommand, OutputResult<LoginResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenHasher _tokenHasher;
        private readonly IJwtTokenService _jwtService;

        public LoginUserCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenHasher tokenHasher,
            IJwtTokenService jwtService)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenHasher = tokenHasher;
            _jwtService = jwtService;
        }

        public async Task<OutputResult<LoginResponseDto>> Handle(
            LoginUserCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                var username = new Username(c.Username);

                var user = await _unitOfWork.Users.GetAsync(u => u.Username == username);

                if (!user.Success || !_passwordHasher.Verify(request.Password, user.Result.PasswordHash.Value))
                    return OutputResult<LoginResponseDto>.Fail("Invalid credentials", ErrorCodes.Unauthorized);


                var permissions = user.Result.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission.PermissionName.Value)
                .Distinct()
                .ToArray();

                var roleLevel = user.Result.UserRoles
                                    .Select(ur => ur.Role.RoleLevel.Value).Max();

                var tokenRequest = new TokenRequest(
                    user.Result.Id.Value,
                    permissions,
                    roleLevel
                );

                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);

                var refreshTokenValue = _jwtService.GenerateRefreshToken();

                var refreshToken = RefreshToken.Create(
                    ID.New(),
                    user.Result.Id,
                    new Token(_tokenHasher.Hash(refreshTokenValue)),
                    DateTime.UtcNow,
                    false,
                    DateTime.UtcNow.AddDays(7));



                await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
                await _unitOfWork.CommitAsync();

                var dto = new LoginResponseDto(accessToken, refreshTokenValue);

                return OutputResult<LoginResponseDto>.Ok(dto);
            });
        }
    }
}