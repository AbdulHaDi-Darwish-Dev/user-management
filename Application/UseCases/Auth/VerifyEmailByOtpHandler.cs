using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth
{
    public sealed class VerifyEmailByOtpHandler
        : BaseHandler<VerifyEmailByOtpCommand, bool>,
          IRequestHandler<VerifyEmailByOtpCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<VerifyEmailByOtpHandler> _logger;

        public VerifyEmailByOtpHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            ILogger<VerifyEmailByOtpHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(VerifyEmailByOtpCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(VerifyEmailByOtpHandler), async _ =>
            {
                try
                {
                    _logger.LogInformation("Email verification by OTP initiated for: {Email}", request.Email);

                    _logger.LogDebug("Verifying OTP for email: {Email}", request.Email);
                    var isValid = await _otpService.VerifyOtpAsync(request.Email, request.Code);

                    if (!isValid)
                    {
                        _logger.LogWarning("Invalid or expired OTP for email: {Email}", request.Email);
                        return OutputResult<bool>.Fail("Invalid or expired code", ErrorCodes.VerificationFailed);
                    }

                    _logger.LogDebug("OTP verified successfully for email: {Email}", request.Email);

                    var email = new Email(request.Email);

                    var user = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Email == email);

                    if (!user.Success || user.Result == null)
                    {
                        _logger.LogWarning("User not found during email verification for: {Email}", request.Email);
                        return OutputResult<bool>.Fail("Email not Found", ErrorCodes.NotFound);
                    }

                    var userData = user.Result;
                    _logger.LogDebug("User found for email verification: {UserId}", userData.Id.Value);

                    userData.VerifyEmail();
                    _logger.LogDebug("Email marked as verified for user: {UserId}", userData.Id.Value);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for email verification - user: {UserId}", userData.Id.Value);

                    _logger.LogInformation("Email successfully verified for user: {UserId}", userData.Id.Value);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during email verification by OTP for: {Email}", request.Email);
                    throw;
                }
            });
        }
    }
}