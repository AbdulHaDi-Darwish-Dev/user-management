using MediatR;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Services.Security;
using Application.Common.Authentication.Services;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth
{
    public sealed class RefreshTokenHandler
        : BaseHandler<RefreshTokenCommand, RefreshTokenDto>,
          IRequestHandler<RefreshTokenCommand, OutputResult<RefreshTokenDto>>
    {
        private readonly ITokenHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IMediator _mediator;

        private readonly ILogger<RefreshTokenHandler> _logger;

        public RefreshTokenHandler(
            ITokenHasher hasher,
            IUnitOfWork unitOfWork,
            IMediator mediator,
            ILogger<RefreshTokenHandler> logger) : base(logger)
        {
            _hasher = hasher;
            _logger = logger;
            _mediator = mediator;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<RefreshTokenDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RefreshTokenHandler), async c =>
            {
                _logger.LogInformation("Token refresh attempt started");

                try
                {
                    var tokenHash = _hasher.Hash(c.RefreshToken);
                    var token = new Token(tokenHash);

                    _logger.LogDebug("Validating refresh token from request");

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
                    _logger.LogDebug("Refresh token found for user: {UserId}", storedToken.UserId.Value);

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
                        _logger.LogWarning("Refresh token expired for user: {UserId}, ExpiresAt: {ExpiresAt}",
                            storedToken.UserId.Value, storedToken.ExpiresAt);
                        return OutputResult<RefreshTokenDto>.Fail(
                            "Refresh token expired",
                            ErrorCodes.TokenExpired
                        );
                    }

                    _logger.LogDebug("Refresh token validated successfully for user: {UserId}", storedToken.UserId.Value);

                    await _unitOfWork.RefreshTokens.RevokeAsync(storedToken);
                    _logger.LogDebug("Old token revoked during token rotation for user: {UserId}", storedToken.UserId.Value);

                    _logger.LogInformation("Generating new session via GenerateLoginResponseHandler for user: {UserId}", storedToken.UserId.Value);

                    var generateLoginResponseCommand = new GenerateLoginResponseCommand(storedToken.User);
                    var loginResponseResult = await _mediator.Send(generateLoginResponseCommand, cancellationToken);

                    if (!loginResponseResult.Success)
                    {
                        _logger.LogError("Failed to generate new login response for user: {UserId}, Error: {ErrorMessage}",
                            storedToken.UserId.Value, loginResponseResult.ErrorMessage);
                        return OutputResult<RefreshTokenDto>.Fail(loginResponseResult.ErrorMessage, loginResponseResult.ErrorCode);
                    }

                    await _unitOfWork.CommitAsync();

                    _logger.LogInformation("Token refresh completed successfully for user: {UserId}", storedToken.UserId.Value);

                    return OutputResult<RefreshTokenDto>.Ok(new RefreshTokenDto(
                        loginResponseResult.Result.AccessToken,
                        loginResponseResult.Result.RefreshToken));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during token refresh process");
                    throw;
                }
            });
        }
    }
}