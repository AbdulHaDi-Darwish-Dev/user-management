using MediatR;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;

namespace Application.UseCases.Auth
{
    internal class ResendEmailVerificationHandler
    : BaseHandler<ResendEmailVerificationCommand, bool>,
      IRequestHandler<ResendEmailVerificationCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISecurityCodeService _otpService;

        public ResendEmailVerificationHandler(
            IUnitOfWork unitOfWork,
            ISecurityCodeService otpService)
        {
            _unitOfWork = unitOfWork;
            _otpService = otpService;
        }

        public async Task<OutputResult<bool>> Handle(
            ResendEmailVerificationCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                var email = new Email(request.Email);

                var user = await _unitOfWork.Users
                    .GetTrackingWithoutRolesAsync(u => u.Email == email);

                if (!user.Success || user.Result == null)
                    return OutputResult<bool>.Fail("Email not found", ErrorCodes.NotFound);


                if (user.Result.IsEmailVerified)
                    return OutputResult<bool>.Ok(true);

                await (c.Type switch
                {
                    ResendType.Token =>
                        _otpService.GenerateAndSendEmailVerificationUrlAsync(user.Result),

                    ResendType.Otp =>
                        _otpService.GenerateAndSendEmailVerificationOtpAsync(user.Result),

                    _ => Task.CompletedTask
                });

                return OutputResult<bool>.Ok(true);
            });
        }
    }
}