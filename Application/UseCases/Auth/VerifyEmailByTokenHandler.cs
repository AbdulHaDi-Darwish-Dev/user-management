using MediatR;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    public sealed class VerifyEmailByTokenHandler
        : BaseHandler<VerifyEmailByTokenCommand, bool>,
          IRequestHandler<VerifyEmailByTokenCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly ISecurityCodeService _otpService;

        public VerifyEmailByTokenHandler(IUnitOfWork unitOfWork, ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(VerifyEmailByTokenCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async _ =>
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