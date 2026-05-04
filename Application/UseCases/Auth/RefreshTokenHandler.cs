using MediatR;
using Domain.Entities;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Application.Services.Security;
using Microsoft.Extensions.Logging;

namespace Application.UseCases.Auth
{
    public sealed class RefreshTokenHandler
        : BaseHandler<RefreshTokenCommand, RefreshTokenDto>,
          IRequestHandler<RefreshTokenCommand, OutputResult<RefreshTokenDto>>
    {
        private readonly ITokenHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtTokenService _jwtService;

        private readonly ILogger<RefreshTokenHandler> _logger;

        public RefreshTokenHandler(
            ITokenHasher hasher,
            IUnitOfWork unitOfWork,
            IJwtTokenService jwtService,
            ILogger<RefreshTokenHandler> logger) : base(logger)
        {
            _hasher = hasher;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
        }

        public async Task<OutputResult<RefreshTokenDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RefreshTokenHandler), async c =>
            {
                _logger.LogInformation("Token refresh attempt started");

                var tokenHash = _hasher.Hash(c.RefreshToken);
                var token = new Token(tokenHash);

                // 1️⃣ جلب التوكن من DB
                var storedTokenResult = await _unitOfWork.RefreshTokens
                    .GetAsync(t => t.Token == token);

                if (!storedTokenResult.Success)
                {
                    _logger.LogWarning("Invalid refresh token provided");
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Invalid refresh token",
                        ErrorCodes.InvalidToken
                    );
                }

                var storedToken = storedTokenResult.Result;

                // تحقق من الصلاحية
                if (storedToken.IsRevoked)
                {
                    _logger.LogWarning("Refresh token is revoked for user: {UserId}", storedToken.UserId.Value);
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Refresh token revoked",
                        ErrorCodes.InvalidToken
                    );
                }

                if (storedToken.ExpiresAt < DateTime.UtcNow)
                {
                    _logger.LogWarning("Refresh token expired for user: {UserId}", storedToken.UserId.Value);
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Refresh token expired",
                        ErrorCodes.TokenExpired
                    );
                }

                _logger.LogDebug("Refresh token validated successfully for user: {UserId}", storedToken.UserId.Value);

                // 2️⃣ Rotation → إلغاء القديم
                storedToken.Revoke();

                // 3️⃣ إنشاء Refresh Token جديد
                var newRefreshTokenValue = _jwtService.GenerateRefreshToken();
                var newRefreshToken = RefreshToken.Create(
                    ID.New(),
                    storedToken.UserId,
                    new Token(_hasher.Hash(newRefreshTokenValue)),
                    DateTime.UtcNow,
                    false,
                    DateTime.UtcNow.AddDays(7)
                );

                await _unitOfWork.RefreshTokens.RevokeAsync(storedToken);
                await _unitOfWork.RefreshTokens.AddAsync(newRefreshToken);
                _logger.LogDebug("Token rotation completed for user: {UserId}", storedToken.UserId.Value);

                // 4️⃣ جلب بيانات User + Roles + Permissions مباشرة
                var user = storedToken.User;

                var permissions = user.UserRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.PermissionName.Value)
                    .Distinct()
                    .ToArray();

                _logger.LogDebug("Permissions loaded for user: {UserId}, count: {PermissionCount}", user.Id.Value, permissions.Length);

                // 5️⃣ إنشاء Access Token
                var roleLevel = user.UserRoles.Select(ur => ur.Role.RoleLevel.Value).Max();
                var tokenRequest = new TokenRequest(user.Id.Value, roleLevel);
                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);

                // 6️⃣ حفظ التغييرات في DB
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("Token successfully refreshed for user: {UserId}", user.Id.Value);

                // 7️⃣ إرجاع النتيجة
                return OutputResult<RefreshTokenDto>.Ok(
                    new RefreshTokenDto(accessToken, newRefreshTokenValue)
                );
            });
        }
    }
}