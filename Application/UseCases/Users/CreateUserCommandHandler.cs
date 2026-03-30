using Shared;
using MediatR;
using Domain.Entities;
using Domain.ValueObjects;
using Application.Repositories;
using Application.Services.Security;
using Application.Common.Interfaces;

namespace Application.UseCases.Users
{
    public sealed class CreateUserCommandHandler
        : BaseHandler<CreateUserCommand, bool>,
          IRequestHandler<CreateUserCommand, OutputResult<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ICurrentUser _currentUser;

        public CreateUserCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ICurrentUser currentUser)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _currentUser = currentUser;
        }

        public async Task<OutputResult<bool>> Handle(
            CreateUserCommand request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async c =>
            {
                var username = new Username(c.Username);
                var passwordHash = _passwordHasher.Hash(c.Password);
                var roleId = ID.From(c.RoleId);

                // 1 تحقق من وجود Role
                var role = await _unitOfWork.Roles.GetAsync(r => r.Id == roleId);
                if (!role.Success)
                    return OutputResult<bool>.Fail("Invalid role", ErrorCodes.UserNotFound);

                var currentUserRoleLevel = RoleLevel.Create(_currentUser.RoleLevel);

                // 2 تحقق من التكرار في DB
                var exists = await _unitOfWork.Users.ExistsAsync(u => u.Username == username);
                if (exists.Success && exists.Result)
                    return OutputResult<bool>.Fail("Username already exists", ErrorCodes.UsernameAlreadyExists);

                // 3 إنشاء الـ Domain
                var user = User.Create(
                    ID.New(),
                    username,
                    new PasswordHash(passwordHash),
                    DateTime.UtcNow);

                // 4️ إضافة Role للمستخدم
                user.AssignRole(role.Result, currentUserRoleLevel); // 🟢 هذا سيضيف UserRole تلقائيًا

                // 5 حفظ
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.CommitAsync();

                return OutputResult<bool>.Ok(true, StatusCode.Created);
            });
        }
    }
}