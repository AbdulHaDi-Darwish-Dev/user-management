using MediatR;
using Application.DTOs;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.UseCases.Services;
using Application.Common.Authentication.Services;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Auth;

public sealed class LoginWithGoogleHandler
    : BaseHandler<LoginWithGoogleCommand, LoginResponseDto>,
      IRequestHandler<LoginWithGoogleCommand, OutputResult<LoginResponseDto>>
{
    private readonly IMediator _mediator;

    private readonly IUnitOfWork _unitOfWork;

    private readonly ILogger<LoginWithGoogleHandler> _logger;

    public LoginWithGoogleHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        ILogger<LoginWithGoogleHandler> logger) : base(logger)
    {
        _logger = logger;
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    public async Task<OutputResult<LoginResponseDto>> Handle(LoginWithGoogleCommand request, CancellationToken cancellationToken)
    {
        return await HandleWithErrorHandlingAsync(request, nameof(LoginWithGoogleHandler), async c =>
        {
            _logger.LogInformation("Initiating Google login process");

            try
            {
                var getExternalUserInfoCommand = new ExternalAuthCommand("Google", request.Token);
                _logger.LogDebug("Sending external authentication command to Google provider");

                var userResult = await _mediator.Send(getExternalUserInfoCommand);

                if (!userResult.Success || userResult.Result is null)
                {
                    _logger.LogWarning("Google external authentication failed. Success: {Success}, Result is null: {ResultIsNull}",
                        userResult.Success, userResult.Result is null);
                    return OutputResult<LoginResponseDto>.Fail("External authentication failed");
                }

                var user = userResult.Result;
                _logger.LogInformation("Google authentication succeeded for user ID: {UserId}", user.Id.Value);

                _logger.LogDebug("User email from Google: {Email}", user.Email.Value ?? "N/A");

                _logger.LogInformation("Generating login response for user: {UserId}", user.Id.Value);

                var generateTokenCommand = new GenerateLoginResponseCommand(user);
                var loginResponse = await _mediator.Send(generateTokenCommand, cancellationToken);

                if (!loginResponse.Success)
                {
                    _logger.LogError("Failed to generate login response for user ID: {UserId}", user.Id.Value);
                    return loginResponse;
                }

                _logger.LogDebug("Committing transaction for user ID: {UserId}", user.Id.Value);
                await _unitOfWork.CommitAsync();

                _logger.LogInformation("Google login process completed successfully for user ID: {UserId}", user.Id.Value);

                return loginResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during Google login process");
                throw;
            }
        });
    }
}