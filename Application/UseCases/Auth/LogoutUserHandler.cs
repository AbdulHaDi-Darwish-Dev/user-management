using MediatR;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Services.Security;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth
{
    public sealed class LogoutUserHandler
        : BaseHandler<LogoutUserCommand, bool>,
          IRequestHandler<LogoutUserCommand, OutputResult<bool>>
    {
        private readonly ITokenHasher _hasher;
        private readonly IUnitOfWork _unitOfWork;

        private readonly ILogger<LogoutUserHandler> _logger;

        public LogoutUserHandler(
            IUnitOfWork unitOfWork,
            ITokenHasher hasher,
            ILogger<LogoutUserHandler> logger) : base(logger)
        {
            _hasher = hasher;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<bool>> Handle(
            LogoutUserCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(LogoutUserHandler), async c =>
            {
                _logger.LogInformation("Logout attempt started");

                try
                {
                    var tokenHash = _hasher.Hash(c.RefreshToken);
                    var token = new Token(tokenHash);

                    _logger.LogDebug("Validating refresh token for logout");

                    var storedTokenResult = await _unitOfWork.RefreshTokens
                        .GetForLogoutAsync(t => t.Token == token);

                    if (!storedTokenResult.Success)
                    {
                        _logger.LogWarning("Invalid refresh token provided during logout");
                        return OutputResult<bool>.Fail("Invalid refresh token", ErrorCodes.InvalidToken);
                    }

                    var storedToken = storedTokenResult.Result;
                    _logger.LogDebug("Refresh token found for user: {UserId}", storedToken.UserId.Value);

                    if (!storedToken.IsRevoked)
                    {
                        storedToken.Revoke();
                        await _unitOfWork.RefreshTokens.RevokeAsync(storedToken);
                        await _unitOfWork.CommitAsync();
                        _logger.LogInformation("Token revoked successfully for user: {UserId}", storedToken.UserId.Value);
                    }
                    else
                    {
                        _logger.LogDebug("Token was already revoked for user: {UserId}", storedToken.UserId.Value);
                    }

                    _logger.LogInformation("User successfully logged out: {UserId}", storedToken.UserId.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during logout process");
                    throw;
                }
            });
        }
    }
}