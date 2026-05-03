using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using BuildingBlocks.Shared.Core;
using Microsoft.Extensions.Logging;
using Application.Services.Security;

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
                // 1️⃣ التحقق من التكرار
                var username = new Username(c.Username);

                var exists = await _unitOfWork.Users.ExistsAsync(u => u.Username == username);
                if (exists.Success && exists.Result)
                    return OutputResult<bool>.Fail("Username already exists", ErrorCodes.Conflict);

                var email = new Email(c.Email);

                var emailExists = await _unitOfWork.Users.ExistsAsync(u => u.Email == email);
                if (emailExists.Success && emailExists.Result)
                    return OutputResult<bool>.Fail("Email already exists", ErrorCodes.Conflict);

                // 2️⃣ Hash password
                var passwordHash = _passwordHasher.Hash(c.Password);

                // 3️⃣ إنشاء المستخدم
                var user = User.Create(
                    ID.New(),
                    username,
                    new PasswordHash(passwordHash),
                    email,
                    isEmailVerified: false,
                    DateTime.UtcNow
                );

                // 4️⃣ جلب أقل RoleLevel ديناميكيًا
                var minRoleLevelResult = await _unitOfWork.Roles.GetMinRoleLevelAsync();

                if (!minRoleLevelResult.Success)
                    return OutputResult<bool>.Fail(
                        "Default role level not found",
                        ErrorCodes.NotFound
                    );

                var minRoleLevel = minRoleLevelResult.Result;

                // 5️⃣ جلب الـ Role المرتبط بأقل Level
                var defaultRoleResult = await _unitOfWork.Roles
                    .GetRoleAsync(r => r.RoleLevel == minRoleLevel);

                if (!defaultRoleResult.Success)
                    return OutputResult<bool>.Fail(
                        "Default role not found",
                        ErrorCodes.NotFound
                    );

                var defaultRole = defaultRoleResult.Result;

                // 6️⃣ تعيين الدور
                user.AssignRole(defaultRole, minRoleLevel);

                // 7️⃣ حفظ
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true, StatusCode.Created);
            });
        }
    }
}