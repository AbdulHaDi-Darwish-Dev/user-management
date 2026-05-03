using MediatR;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;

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
                var (isValid, userId) = await _otpService.VerifyTokenAsync(request.Token);

                if (!isValid)
                    return OutputResult<bool>.Fail("Invalid or expired token", ErrorCodes.VerificationFailed);

                var user = await _unitOfWork.Users.GetTrackingWithoutRolesAsync(u => u.Id == userId);

                user.Result.VerifyEmail();

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}