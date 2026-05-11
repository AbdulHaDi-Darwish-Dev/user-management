using MediatR;
using Domain.Entities;
using Application.DTOs;
using Domain.ValueObjects;
using Application.Services;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Services.Security;
using Application.Common.Authentication.Services;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth;

public sealed class LoginUserHandler
    : BaseHandler<LoginUserCommand, LoginResponseDto>,
      IRequestHandler<LoginUserCommand, OutputResult<LoginResponseDto>>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISecurityCodeService _otpService;


    private readonly ILogger<LoginUserHandler> _logger;

    public LoginUserHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ISecurityCodeService otpService,
        ILogger<LoginUserHandler> logger) : base(logger)
    {
        _logger = logger;
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _otpService = otpService;
        _passwordHasher = passwordHasher;
    }

    public async Task<OutputResult<LoginResponseDto>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        return await HandleWithErrorHandlingAsync(request, nameof(LoginUserHandler), async c =>
        {
            _logger.LogInformation("Login attempt started for identifier: {Identifier}", c.Identifier);
            User? user = null;

            // 1️⃣ تحديد Email أو Username
            try
            {
                var email = new Email(c.Identifier);
                var result = await _unitOfWork.Users.GetAsync(u => u.Email == email);
                user = result.Result;
                if (user is not null)
                    _logger.LogInformation("User found by email: {UserId}", user.Id.Value);
            }
            catch
            {
                _logger.LogDebug("Email lookup failed for identifier: {Identifier}, attempting username lookup", c.Identifier);
                var username = new Username(c.Identifier);
                var result = await _unitOfWork.Users.GetAsync(u => u.Username == username);
                user = result.Result;
                if (user is not null)
                    _logger.LogInformation("User found by username: {UserId}", user.Id.Value);
            }

            // 2️⃣ تحقق من المستخدم والباسورد
            if (user is null || !_passwordHasher.Verify(c.Password, user.PasswordHash.Value))
            {
                _logger.LogWarning("Failed login attempt for identifier: {Identifier}", c.Identifier);
                return OutputResult<LoginResponseDto>.Fail("Invalid credentials", ErrorCodes.Unauthorized);
            }

            // 🔥 3️⃣ تحقق من تفعيل الإيميل
            if (!user.IsEmailVerified)
            {
                _logger.LogInformation("Email verification required for user: {UserId}", user.Id.Value);
                await _otpService.GenerateAndSendEmailVerificationOtpAsync(user);

                return OutputResult<LoginResponseDto>.Ok(new LoginResponseDto
                {
                    RequiresVerification = true,
                    Message = "Email not verified. Verification code sent."
                });
            }

            _logger.LogInformation("Generating login response for user: {UserId}", user.Id.Value);

            var generateTokenCommand = new GenerateLoginResponseCommand(user);
            var loginResponse = await _mediator.Send(generateTokenCommand, cancellationToken);

            await _unitOfWork.CommitAsync();

            return loginResponse;
        });
    }
}