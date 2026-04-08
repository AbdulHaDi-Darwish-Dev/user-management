using Shared;
using MediatR;
using System.Data;
using Domain.Entities;
using System.Text.Json;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;
using Application.Common.Interfaces;

namespace Application.UseCases.Auth
{
    public sealed class LoginUserCommandHandler
        : BaseHandler<LoginUserCommand, LoginResponseDto>,
          IRequestHandler<LoginUserCommand, OutputResult<LoginResponseDto>>
    {
        private readonly ICacheService _cache;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenHasher _tokenHasher;
        private readonly IJwtTokenService _jwtService;

        public LoginUserCommandHandler(
            ICacheService cache,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenHasher tokenHasher,
            IJwtTokenService jwtService)
        {
            _cache = cache;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenHasher = tokenHasher;
            _jwtService = jwtService;
        }

        public async Task<OutputResult<LoginResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                // 1️⃣ تحقق المستخدم وكلمة السر
                var username = new Username(c.Username);

                var userResult = await _unitOfWork.Users.GetAsync(u => u.Username == username);
                if (!userResult.Success || !_passwordHasher.Verify(c.Password, userResult.Result.PasswordHash.Value))
                    return OutputResult<LoginResponseDto>.Fail("Invalid credentials", ErrorCodes.Unauthorized);

                var user = userResult.Result;

                // 2️⃣ الحصول على كل Role IDs للمستخدم
                var roleIds = user.UserRoles.Select(ur => ur.Role.Id.Value).ToList();

                // 3️⃣ توليد مفتاح الكاش الديناميكي مع Version لكل Role
                var cacheKey = await _cache.BuildUserPermissionsKeyAsync(user.Id.Value, roleIds);

                // 4️⃣ حاول الحصول على الصلاحيات من الكاش أولاً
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
                    // إذا لم تكن موجودة بالكاش، استخرجها من قاعدة البيانات
                    permissions = user.UserRoles
                        .SelectMany(ur => ur.Role.RolePermissions)
                        .Select(rp => rp.Permission.PermissionName.Value)
                        .Distinct()
                        .ToArray();

                    // خزّنها في الكاش مع صلاحية انتهاء
                    await _cache.SetAsync(cacheKey, new { Permissions = permissions }, TimeSpan.FromHours(1));
                }

                // 5️⃣ تحديد أعلى RoleLevel للمستخدم
                var roleLevel = user.UserRoles.Select(ur => ur.Role.RoleLevel.Value).Max();

                // 6️⃣ إنشاء Access Token و Refresh Token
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

                // 7️⃣ بناء DTO للإرجاع
                var dto = new LoginResponseDto(accessToken, refreshTokenValue);

                return OutputResult<LoginResponseDto>.Ok(dto);
            });
        }
    }
}