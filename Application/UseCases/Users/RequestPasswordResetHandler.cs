using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using System.Reflection.Metadata.Ecma335;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class RequestPasswordResetHandler
        : BaseHandler<RequestPasswordResetCommand, bool>,
          IRequestHandler<RequestPasswordResetCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<RequestPasswordResetHandler> _logger;

        public RequestPasswordResetHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            ILogger<RequestPasswordResetHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestPasswordResetCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RequestPasswordResetHandler), async _ =>
            {
                try
                {
                    _logger.LogInformation("Password reset request initiated for email: {Email}", request.Email);

                    var email = new Email(request.Email);

                    var user = await _unitOfWork.Users
                        .GetWithoutRolesAsync(u => u.Email == email);

                    // 🔥 لا نكشف إذا المستخدم موجود
                    if (!user.Success || user.Result == null)
                    {
                        _logger.LogInformation("Password reset requested for non-existent email: {Email} - returning success for security", request.Email);
                        return OutputResult<bool>.Ok(true);
                    }

                    _logger.LogDebug("User found for password reset request: {UserId}", user.Result.Id.Value);

                    try
                    {
                        switch (request.TypeVerification)
                        {
                            case TypeVerification.Otp:
                                _logger.LogDebug("Generating and sending OTP for password reset: {Email}", request.Email);
                                await _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result);
                                _logger.LogInformation("OTP sent successfully for password reset: {Email}", request.Email);
                                break;

                            case TypeVerification.Token:
                                _logger.LogDebug("Generating and sending password reset token: {Email}", request.Email);
                                await _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result);
                                _logger.LogInformation("Password reset token sent successfully: {Email}", request.Email);
                                break;

                            default:
                                _logger.LogWarning("Unknown verification type requested: {VerificationType}", request.TypeVerification);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error sending password reset verification to email: {Email}", request.Email);
                        return OutputResult<bool>.Ok(true);
                    }

                    _logger.LogInformation("Password reset request completed successfully for email: {Email}", request.Email);
                    return OutputResult<bool>.Ok(true);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred during password reset request");
                    throw;
                }
            });
        }
    }
}