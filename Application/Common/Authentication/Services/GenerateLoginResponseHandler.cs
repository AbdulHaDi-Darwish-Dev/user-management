using MediatR;
using Domain.Entities;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.Interfaces;
using Application.Services.Security;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.Common.Authentication.Services;

public sealed class GenerateLoginResponseHandler
    : BaseHandler<GenerateLoginResponseCommand, LoginResponseDto>,
      IRequestHandler<GenerateLoginResponseCommand, OutputResult<LoginResponseDto>>
{
    private readonly ICacheService _cache;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenHasher _tokenHasher;
    private readonly IJwtTokenService _jwtService;

    private readonly ILogger<GenerateLoginResponseHandler> _logger;

    public GenerateLoginResponseHandler(
        ICacheService cache,
        IUnitOfWork unitOfWork,
        ITokenHasher tokenHasher,
        IJwtTokenService jwtService,
        ILogger<GenerateLoginResponseHandler> logger) : base(logger)
    {
        _cache = cache;
        _logger = logger;
        _jwtService = jwtService;
        _unitOfWork = unitOfWork;
        _tokenHasher = tokenHasher;
    }

    public async Task<OutputResult<LoginResponseDto>> Handle(GenerateLoginResponseCommand request, CancellationToken cancellationToken)
    {
        return await HandleWithErrorHandlingAsync(request, nameof(GenerateLoginResponseHandler), async c =>
        {
            var user = request.User;
            _logger.LogInformation("Processing login response for user with ID: {UserId}", user.Id.Value);

            try
            {
                // Roles
                var roleIds = user.UserRoles
                    .Select(ur => ur.Role.Id.Value)
                    .ToList();

                _logger.LogDebug("User has {RoleCount} roles assigned", roleIds.Count);

                // Cache Key
                var cacheKey = await _cache.BuildUserPermissionsKeyAsync(
                    user.Id.Value,
                    roleIds);

                // Permissions
                var permissions = user.UserRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.PermissionName.Value)
                    .Distinct()
                    .ToArray();

                _logger.LogDebug("User has {PermissionCount} permissions", permissions.Length);

                // Cache DTO
                var cacheDto = new UserPermissionsCacheDto
                {
                    Permissions = permissions
                };

                await _cache.SetAsync(
                    cacheKey,
                    cacheDto,
                    TimeSpan.FromHours(1));

                _logger.LogInformation("User permissions cached successfully with key: {CacheKey}", cacheKey);

                // Highest RoleLevel
                var roleLevel = user.UserRoles
                    .Select(ur => ur.Role.RoleLevel.Value)
                    .Max();

                _logger.LogDebug("Highest role level for user: {RoleLevel}", roleLevel);

                // Tokens
                var tokenRequest = new TokenRequest(
                    user.Id.Value,
                    roleLevel);

                var accessToken = _jwtService.GenerateAccessToken(tokenRequest);
                _logger.LogInformation("Access token generated successfully for user ID: {UserId}", user.Id.Value);

                var refreshTokenValue = _jwtService.GenerateRefreshToken();
                _logger.LogDebug("Refresh token generated");

                var refreshToken = RefreshToken.Create(
                    ID.New(),
                    user.Id,
                    new Token(_tokenHasher.Hash(refreshTokenValue)),
                    DateTime.UtcNow,
                    false,
                    DateTime.UtcNow.AddDays(7));

                await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
                _logger.LogInformation("Refresh token persisted for user ID: {UserId}", user.Id.Value);

                _logger.LogInformation("Login response generated successfully for user ID: {UserId}", user.Id.Value);

                return OutputResult<LoginResponseDto>.Ok(
                    new LoginResponseDto
                    {
                        AccessToken = accessToken,
                        RefreshToken = refreshTokenValue
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while generating login response for user ID: {UserId}", user.Id.Value);
                throw;
            }
        });
    }
}