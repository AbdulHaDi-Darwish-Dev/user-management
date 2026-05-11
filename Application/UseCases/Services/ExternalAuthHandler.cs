using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using Application.UseCases.Users;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using BuildingBlocks.Identity.Services;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Services;

public sealed class ExternalAuthHandler
    : BaseHandler<ExternalAuthCommand, User>,
      IRequestHandler<ExternalAuthCommand, OutputResult<User>>
{
    private readonly IMediator _mediator;

    private readonly IUnitOfWork _unitOfWork;

    private readonly ExternalAuthManager _externalManager;

    private readonly ILogger<ExternalAuthHandler> _logger;

    public ExternalAuthHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        ExternalAuthManager externalAuthManager,
        ILogger<ExternalAuthHandler> logger) : base(logger)
    {
        _logger = logger;
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _externalManager = externalAuthManager;
    }

    public async Task<OutputResult<User>> Handle(ExternalAuthCommand request, CancellationToken cancellationToken)
    {
        return await HandleWithErrorHandlingAsync(request, nameof(ExternalAuthHandler), async c =>
        {
            _logger.LogInformation("Processing external authentication via provider: {Provider}", request.Provider);

            try
            {
                var externalUser = await _externalManager.GetExternalUserInfoAsync(request.Provider, request.Token);
                _logger.LogDebug("External user info retrieved from provider: {Provider}", request.Provider);

                var email = new Email(externalUser.Email);

                var userResult = await _unitOfWork.Users.GetAsync(u => u.Email == email);
                User? user = userResult.Success ? userResult.Result : null;

                if (user != null)
                {
                    _logger.LogInformation("Existing user found for external provider: {UserId}, Provider: {Provider}",
                        user.Id.Value, request.Provider);
                }
                else
                {
                    _logger.LogInformation("New external user detected from provider: {Provider}, attempting registration",
                        request.Provider);

                    var suggestedUsername = externalUser.Email.Split('@')[0];
                    var password = Guid.NewGuid().ToString("N");

                    _logger.LogDebug("Creating new user from external provider with username: {Username}, Provider: {Provider}",
                        suggestedUsername, request.Provider);

                    var command = new RegisterUserCommand(
                        username: suggestedUsername,
                        password: password,
                        email: email.Value,
                        isExternalUser: true);

                    var registrationResult = await _mediator.Send(command);

                    if (!registrationResult.Success)
                    {
                        _logger.LogWarning("Failed to register external user from provider: {Provider}, Error: {ErrorMessage}",
                            request.Provider, registrationResult.ErrorMessage);
                    }
                    else
                    {
                        _logger.LogDebug("External user registration succeeded for provider: {Provider}", request.Provider);

                        var newUserResult = await _unitOfWork.Users.GetAsync(u => u.Email == email);
                        user = newUserResult.Success ? newUserResult.Result : null;

                        if (user != null)
                        {
                            _logger.LogInformation("New external user successfully created: {UserId}, Provider: {Provider}",
                                user.Id.Value, request.Provider);
                        }
                    }
                }

                _logger.LogInformation("External authentication completed successfully for provider: {Provider}", request.Provider);
                return OutputResult<User>.Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during external authentication via provider: {Provider}", request.Provider);
                throw;
            }
        });
    }
}