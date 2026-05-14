using MediatR;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth
{
    public sealed class VerifyEmailByTokenHandler
        : BaseHandler<VerifyEmailByTokenCommand, bool>,
          IRequestHandler<VerifyEmailByTokenCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<VerifyEmailByTokenHandler> _logger;

        public VerifyEmailByTokenHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            ILogger<VerifyEmailByTokenHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(VerifyEmailByTokenCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(VerifyEmailByTokenHandler), async _ =>
            {
                try
                {
                    _logger.LogInformation("Email verification by token initiated");

                    _logger.LogDebug("Verifying email verification token");
                    var (isValid, userId) = await _otpService.VerifyTokenAsync(request.Token);

                    if (!isValid)
                    {
                        _logger.LogWarning("Invalid or expired email verification token");
                        return OutputResult<bool>.Fail("Invalid or expired token", ErrorCodes.VerificationFailed);
                    }

                    _logger.LogDebug("Token verified successfully. User ID: {UserId}", userId?.Value);

                    var user = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Id == userId);

                    if (user.Result is null)
                    {
                        _logger.LogWarning("User not found during email verification by token: {UserId}", userId?.Value);
                        return OutputResult<bool>.Fail("User not found", ErrorCodes.NotFound);
                    }

                    var userData = user.Result;
                    _logger.LogDebug("User found for email verification: {UserId}", userData.Id.Value);

                    userData.VerifyEmail();
                    _logger.LogDebug("Email marked as verified for user: {UserId}", userData.Id.Value);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for email verification - user: {UserId}", userData.Id.Value);

                    _logger.LogInformation("Email successfully verified by token for user: {UserId}", userData.Id.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during email verification by token");
                    throw;
                }
            });
        }
    }
}