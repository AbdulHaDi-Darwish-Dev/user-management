using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Services.Security;
using Application.Common.ErrorsAndExceptionsHandler;

namespace Application.UseCases.Users
{
    public sealed class RegisterUserHandler
        : BaseHandler<RegisterUserCommand, bool>,
          IRequestHandler<RegisterUserCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        private readonly ILogger<RegisterUserHandler> _logger;

        public RegisterUserHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ILogger<RegisterUserHandler> logger) : base(logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, nameof(RegisterUserHandler), async c =>
            {
                try
                {
                    _logger.LogInformation("Registration attempt started for username: {Username}", c.Username);

                    // 1️⃣ التحقق من التكرار
                    var username = new Username(c.Username);

                    _logger.LogDebug("Checking if username is available: {Username}", c.Username);
                    var exists = await _unitOfWork.Users.ExistsAsync(u => u.Username == username);
                    if (exists.Success && exists.Result)
                    {
                        _logger.LogWarning("Registration failed: Username already exists - {Username}", c.Username);
                        return OutputResult<bool>.Fail("Username already exists", ErrorCodes.Conflict);
                    }

                    var email = new Email(c.Email);

                    _logger.LogDebug("Checking if email is available: {Email}", c.Email);
                    var emailExists = await _unitOfWork.Users.ExistsAsync(u => u.Email == email);
                    if (emailExists.Success && emailExists.Result)
                    {
                        _logger.LogWarning("Registration failed: Email already exists - {Email}", c.Email);
                        return OutputResult<bool>.Fail("Email already exists", ErrorCodes.Conflict);
                    }

                    _logger.LogDebug("Username and email validation passed for: {Username}", c.Username);

                    // 2️⃣ Hash password
                    _logger.LogDebug("Hashing password for new user: {Username}", c.Username);
                    var passwordHash = _passwordHasher.Hash(c.Password);

                    // 3️⃣ إنشاء المستخدم
                    var user = User.Create(
                        ID.New(),
                        username,
                        new PasswordHash(passwordHash),
                        email,
                        isEmailVerified: request.IsExternalUser,
                        DateTime.UtcNow
                    );

                    _logger.LogDebug("User entity created with ID: {UserId}, Username: {Username}, IsExternal: {IsExternal}", 
                        user.Id.Value, c.Username, request.IsExternalUser);

                    // 4️⃣ جلب أقل RoleLevel ديناميكيًا
                    _logger.LogDebug("Fetching minimum role level for default assignment");
                    var minRoleLevelResult = await _unitOfWork.Roles.GetMinRoleLevelAsync();

                    if (!minRoleLevelResult.Success)
                    {
                        _logger.LogError("Failed to fetch default role level for new user: {UserId}", user.Id.Value);
                        return OutputResult<bool>.Fail(
                            "Default role level not found",
                            ErrorCodes.NotFound
                        );
                    }

                    var minRoleLevel = minRoleLevelResult.Result;
                    _logger.LogDebug("Minimum role level retrieved: {MinRoleLevel}", minRoleLevel);

                    // 5️⃣ جلب الـ Role المرتبط بأقل Level
                    _logger.LogDebug("Fetching default role for level: {RoleLevel}", minRoleLevel);
                    var defaultRoleResult = await _unitOfWork.Roles
                        .GetRoleAsync(r => r.RoleLevel == minRoleLevel);

                    if (!defaultRoleResult.Success)
                    {
                        _logger.LogError("Failed to fetch default role for level: {RoleLevel}, UserId: {UserId}", minRoleLevel, user.Id.Value);
                        return OutputResult<bool>.Fail(
                            "Default role not found",
                            ErrorCodes.NotFound
                        );
                    }

                    var defaultRole = defaultRoleResult.Result;
                    _logger.LogDebug("Default role retrieved: {RoleName} (Level: {RoleLevel})", defaultRole.RoleName.Value, minRoleLevel);

                    // 6️⃣ تعيين الدور
                    user.AssignRole(defaultRole, minRoleLevel);
                    _logger.LogDebug("Default role assigned to user {UserId}: {RoleName}", user.Id.Value, defaultRole.RoleName.Value);

                    // 7️⃣ حفظ
                    await _unitOfWork.Users.AddAsync(user);
                    _logger.LogDebug("User added to repository: {UserId}", user.Id.Value);

                    await _unitOfWork.CommitAsync();
                    _logger.LogInformation("Database changes committed for new user: {UserId}", user.Id.Value);

                    _logger.LogInformation("User successfully registered: {UserId} with username: {Username}", user.Id.Value, c.Username);
                    return OutputResult<bool>.Ok(true, StatusCode.Created);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during user registration for username: {Username}", c.Username);
                    throw;
                }
            });
        }
    }
}