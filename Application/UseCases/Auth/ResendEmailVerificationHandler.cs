using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth
{
    internal class ResendEmailVerificationHandler
    : BaseHandler<ResendEmailVerificationCommand, bool>,
      IRequestHandler<ResendEmailVerificationCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        private readonly ILogger<ResendEmailVerificationHandler> _logger;

        public ResendEmailVerificationHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService,
            ILogger<ResendEmailVerificationHandler> logger) : base(logger)
        {
            _logger = logger;
            _otpService = otpService;
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<bool>> Handle(
            ResendEmailVerificationCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(ResendEmailVerificationHandler), async _ =>
            {
                var email = new Email(request.Email);

                var user = await _unitOfWork.Users
                    .GetTrackingWithoutRolesAsync(u => u.Email == email);

                if (!user.Success || user.Result == null)
                {
                    _logger.LogWarning("Resend verification requested for non-existent email: {Email}", request.Email);
                    return OutputResult<bool>.Fail("Email not found", ErrorCodes.NotFound);
                }

                if (user.Result.IsEmailVerified)
                {
                    _logger.LogDebug("Resend verification requested for already verified email: {Email}", request.Email);
                    return OutputResult<bool>.Ok(true);
                }

                try
                {
                    await (request.Type switch
                    {
                        ResendType.Token =>
                            _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result),

                        ResendType.Otp =>
                            _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result),

                        _ => Task.CompletedTask
                    });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending verification code to email: {Email}", request.Email);
                }

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}