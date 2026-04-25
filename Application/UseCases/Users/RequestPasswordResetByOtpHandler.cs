using Shared;
using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;

namespace Application.UseCases.Users
{
    public sealed class RequestPasswordResetByOtpHandler
        : BaseHandler<RequestPasswordResetByOtpCommand, bool>,
          IRequestHandler<RequestPasswordResetByOtpCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        public RequestPasswordResetByOtpHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            RequestPasswordResetByOtpCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async _ =>
            {
                var email = new Email(request.Email);

                var user = await _unitOfWork.Users
                    .GetWithoutRolesAsync(u => u.Email == email);

                // 🔥 لا نكشف إذا المستخدم موجود
                if (!user.Success || user.Result == null)
                    return OutputResult<bool>.Ok(true);

                // 🔐 إرسال OTP
                await _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result);

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}