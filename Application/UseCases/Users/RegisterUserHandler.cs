using Shared;
using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;

namespace Application.UseCases.Users
{
    public sealed class RegisterUserHandler
        : BaseHandler<RegisterUserCommand, bool>,
          IRequestHandler<RegisterUserCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<OutputResult<bool>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                // تحقق من التكرار في DB
                var username = new Username(c.Username);
                var rolename = new RoleName("User");

                var exists = await _unitOfWork.Users.ExistsAsync(u => u.Username == username);
                if (exists.Success && exists.Result)
                    return OutputResult<bool>.Fail("Username already exists", ErrorCodes.UsernameAlreadyExists);

                var email = new Email(c.Email);
                var emailExists = await _unitOfWork.Users.ExistsAsync(u => u.Email == email);
                if (emailExists.Success && emailExists.Result)
                    return OutputResult<bool>.Fail("Email already exists", ErrorCodes.EmailAlreadyExists);

                // Hash الباسورد
                var passwordHash = _passwordHasher.Hash(c.Password);

                // إنشاء المستخدم
                var user = User.Create(
                    ID.New(),
                    username,
                    new PasswordHash(passwordHash),
                    email,
                    isEmailVerified: false,
                    DateTime.UtcNow
                );

                // جلب Role User من قاعدة البيانات
                var roleUser = await _unitOfWork.Roles.GetAsync(r => r.RoleName == rolename);
                if (!roleUser.Success)
                    return OutputResult<bool>.Fail("Default role not found", ErrorCodes.RoleNotFound);

                // تعيين Role User للمستخدم تلقائيًا
                var defaultRoleLevel = RoleLevel.Create(roleUser.Result.RoleLevel.Value); // إذا تستخدم RoleLevel
                user.AssignRole(roleUser.Result, defaultRoleLevel);

                // حفظ المستخدم
                await _unitOfWork.Users.AddAsync(user);

                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true, StatusCode.Created);
            });
        }
    }
}