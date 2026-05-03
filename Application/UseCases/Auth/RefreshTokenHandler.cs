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
                var tokenHash = _hasher.Hash(c.RefreshToken);
                var token = new Token(tokenHash);

                // 1️⃣ جلب التوكن من DB
                var storedTokenResult = await _unitOfWork.RefreshTokens
                    .GetAsync(t => t.Token == token);

                if (!storedTokenResult.Success)
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Invalid refresh token",
                        ErrorCodes.InvalidToken
                    );

                var storedToken = storedTokenResult.Result;

                // تحقق من الصلاحية
                if (storedToken.IsRevoked)
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Refresh token revoked",
                        ErrorCodes.InvalidToken
                    );

                if (storedToken.ExpiresAt < DateTime.UtcNow)
                    return OutputResult<RefreshTokenDto>.Fail(
                        "Refresh token expired",
                        ErrorCodes.TokenExpired
                    );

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

                // 4️⃣ جلب بيانات User + Roles + Permissions مباشرة
                var user = storedToken.User;

                var permissions = user.UserRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.PermissionName.Value)
                    .Distinct()
                    .ToArray();

                // 5️⃣ إنشاء Access Token
                var roleLevel = user.UserRoles.Select(ur => ur.Role.RoleLevel.Value).Max();
                var tokenRequest = new TokenRequest(user.Id.Value, roleLevel);
                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);

                // 6️⃣ حفظ التغييرات في DB
                await _unitOfWork.CommitAsync();

                // 7️⃣ إرجاع النتيجة
                return OutputResult<RefreshTokenDto>.Ok(
                    new RefreshTokenDto(accessToken, newRefreshTokenValue)
                );
            });
        }
    }
}