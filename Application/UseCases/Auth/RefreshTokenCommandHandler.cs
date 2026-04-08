using Shared;
using MediatR;
using Domain.Entities;
using System.Text.Json;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;
using Application.Common.Interfaces;

namespace Application.UseCases.Auth
{
    public sealed class RefreshTokenCommandHandler
        : BaseHandler<RefreshTokenCommand, LoginResponseDto>,
          IRequestHandler<RefreshTokenCommand, OutputResult<LoginResponseDto>>
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenHasher _hasher;
        private readonly IJwtTokenService _jwtService;

        public RefreshTokenCommandHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            ITokenHasher hasher,
            IJwtTokenService jwtService)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
            _hasher = hasher;
            _jwtService = jwtService;
        }

        public async Task<OutputResult<LoginResponseDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                var tokenHash = _hasher.Hash(c.RefreshToken);
                var token = new Token(tokenHash);

                // 1️⃣ جلب التوكن من DB
                var storedTokenResult = await _unitOfWork.RefreshTokens
                    .GetAsync(t => t.Token == token);

                if (!storedTokenResult.Success)
                    return OutputResult<LoginResponseDto>.Fail(
                        "Invalid refresh token",
                        ErrorCodes.InvalidToken
                    );

                var storedToken = storedTokenResult.Result;

                // تحقق من الصلاحية
                if (storedToken.IsRevoked)
                    return OutputResult<LoginResponseDto>.Fail(
                        "Refresh token revoked",
                        ErrorCodes.InvalidToken
                    );

                if (storedToken.ExpiresAt < DateTime.UtcNow)
                    return OutputResult<LoginResponseDto>.Fail(
                        "Refresh token expired",
                        ErrorCodes.RefreshTokenExpired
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

                // 4️⃣ جلب بيانات User + Roles + Permissions إذا لم تكن موجودة في الكاش
                var user = storedToken.User;

                var cacheKey = await _cache.BuildUserPermissionsKeyAsync(
                    user.Id.Value,
                    user.UserRoles.Select(ur => ur.Role.Id.Value).ToList()
                );

                var cachedPermissions = await _cache.GetAsync<object>(cacheKey);

                string[] permissions;
                if (cachedPermissions != null)
                {
                    permissions = ((JsonElement)cachedPermissions).GetProperty("Permissions")
                                 .EnumerateArray()
                                 .Select(x => x.GetString()!)
                                 .ToArray();
                }
                else
                {
                    // جلب الصلاحيات من DB
                    permissions = user.UserRoles
                        .SelectMany(ur => ur.Role.RolePermissions)
                        .Select(rp => rp.Permission.PermissionName.Value)
                        .Distinct()
                        .ToArray();

                    await _cache.SetAsync(cacheKey, new { Permissions = permissions }, TimeSpan.FromHours(1));
                }

                // 5️⃣ إنشاء Access Token
                var roleLevel = user.UserRoles.Select(ur => ur.Role.RoleLevel.Value).Max();
                var tokenRequest = new TokenRequest(user.Id.Value, roleLevel);
                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);

                // 6️⃣ حفظ التغييرات في DB
                await _unitOfWork.CommitAsync();

                // 7️⃣ إرجاع النتيجة
                return OutputResult<LoginResponseDto>.Ok(
                    new LoginResponseDto(accessToken, newRefreshTokenValue)
                );
            });
        }
    }
}