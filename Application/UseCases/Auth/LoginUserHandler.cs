using MediatR;
using System.Data;
using Domain.Entities;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Services.Security;
using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth
{
    public sealed class LoginUserHandler
        : BaseHandler<LoginUserCommand, LoginResponseDto>,
          IRequestHandler<LoginUserCommand, OutputResult<LoginResponseDto>>
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;
        private readonly ITokenHasher _tokenHasher;
        private readonly IJwtTokenService _jwtService;
        private readonly IPasswordHasher _passwordHasher;

        private readonly ILogger<LoginUserHandler> _logger;

        public LoginUserHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            ITokenHasher tokenHasher,
            IJwtTokenService jwtService,
            IPasswordHasher passwordHasher,
            ILogger<LoginUserHandler> logger) : base(logger)
        {
            _cache = cache;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenHasher = tokenHasher;
            _jwtService = jwtService;
            _otpService = otpService;
        }

        public async Task<OutputResult<LoginResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(LoginUserHandler), async c =>
            {
                _logger.LogInformation("Login attempt started for identifier: {Identifier}", c.Identifier);
                User? user = null;

                // 1️⃣ تحديد Email أو Username
                try
                {
                    var email = new Email(c.Identifier);
                    var result = await _unitOfWork.Users.GetAsync(u => u.Email == email);
                    user = result.Result;
                    if (user is not null)
                        _logger.LogInformation("User found by email: {UserId}", user.Id.Value);
                }
                catch
                {
                    _logger.LogDebug("Email lookup failed for identifier: {Identifier}, attempting username lookup", c.Identifier);
                    var username = new Username(c.Identifier);
                    var result = await _unitOfWork.Users.GetAsync(u => u.Username == username);
                    user = result.Result;
                    if (user is not null)
                        _logger.LogInformation("User found by username: {UserId}", user.Id.Value);
                }

                // 2️⃣ تحقق من المستخدم والباسورد
                if (user is null || !_passwordHasher.Verify(c.Password, user.PasswordHash.Value))
                {
                    _logger.LogWarning("Failed login attempt for identifier: {Identifier}", c.Identifier);
                    return OutputResult<LoginResponseDto>.Fail("Invalid credentials", ErrorCodes.Unauthorized);
                }

                // 🔥 3️⃣ تحقق من تفعيل الإيميل
                if (!user.IsEmailVerified)
                {
                    _logger.LogInformation("Email verification required for user: {UserId}", user.Id.Value);
                    await _otpService.GenerateAndSendEmailVerificationOtpAsync(user);

                    return OutputResult<LoginResponseDto>.Ok(new LoginResponseDto
                    {
                        RequiresVerification = true,
                        Message = "Email not verified. Verification code sent."
                    });
                }

                // 4️⃣ الحصول على Role IDs
                var roleIds = user.UserRoles.Select(ur => ur.Role.Id.Value).ToList();
                _logger.LogDebug("User {UserId} has {RoleCount} roles", user.Id.Value, roleIds.Count);

                // 5️⃣ Cache Key
                var cacheKey = await _cache.BuildUserPermissionsKeyAsync(user.Id.Value, roleIds);

                // 6️⃣ تحديث الصلاحيات في الكاش
                var permissions = user.UserRoles
                     .SelectMany(ur => ur.Role.RolePermissions)
                     .Select(rp => rp.Permission.PermissionName.Value)
                     .Distinct()
                     .ToArray();

                await _cache.SetAsync(cacheKey, new { Permissions = permissions }, TimeSpan.FromHours(1));
                _logger.LogDebug("Cached {PermissionCount} permissions for user {UserId}", permissions.Length, user.Id.Value);

                // 7️⃣ أعلى RoleLevel
                var roleLevel = user.UserRoles.Select(ur => ur.Role.RoleLevel.Value).Max();

                // 8️⃣ Tokens
                var tokenRequest = new TokenRequest(user.Id.Value, roleLevel);

                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);
                var refreshTokenValue = _jwtService.GenerateRefreshToken();

                var refreshToken = RefreshToken.Create(
                    ID.New(),
                    user.Id,
                    new Token(_tokenHasher.Hash(refreshTokenValue)),
                    DateTime.UtcNow,
                    false,
                    DateTime.UtcNow.AddDays(7));

                await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("Successful login for user: {UserId}", user.Id.Value);
                return OutputResult<LoginResponseDto>.Ok(new LoginResponseDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshTokenValue
                });
            });
        }
    }
}