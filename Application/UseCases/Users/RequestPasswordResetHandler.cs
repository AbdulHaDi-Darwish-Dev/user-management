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
                var email = new Email(request.Email);

                var user = await _unitOfWork.Users
                    .GetWithoutRolesAsync(u => u.Email == email);

                // 🔥 لا نكشف إذا المستخدم موجود
                if (!user.Success || user.Result == null)
                {
                    _logger.LogWarning("Password reset requested for non-existent email: {Email}", request.Email);
                    return OutputResult<bool>.Ok(true);
                }

                try
                {
                    switch (request.TypeVerification)
                    {
                        case TypeVerification.Otp:
                            await _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result);
                            break;

                        case TypeVerification.Token:
                            await _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending password reset verification to email: {Email}", request.Email);
                    return OutputResult<bool>.Ok(true);
                }

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}