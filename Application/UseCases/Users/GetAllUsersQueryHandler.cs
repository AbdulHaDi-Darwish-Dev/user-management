using Shared;
using MediatR;
using Application.DTOs;
using Application.Repositories;

namespace Application.UseCases.Users
{
    public sealed class GetAllUsersQueryHandler
        : BaseHandler<GetAllUsersQuery, ICollection<UsersDto>>,
          IRequestHandler<GetAllUsersQuery, OutputResult<ICollection<UsersDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllUsersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OutputResult<ICollection<UsersDto>>> Handle(
            GetAllUsersQuery request,
            CancellationToken cancellationToken)
        {
            return await HandleWithErrorHandlingAsync(request, async q =>
            {
                var usersResult = await _unitOfWork.Users.GetAllAsync();

                if (!usersResult.Success)
                    return OutputResult<ICollection<UsersDto>>.Fail("Could not fetch users", ErrorCodes.UserNotFound);

                var usersDto = usersResult.Result
                    .Select(r =>
                            new UsersDto
                            {
                                Id = r.Id.Value,
                                Username = r.Username.Value,
                                RoleName = r.UserRoles.Select(ur => ur.Role.RoleName.Value).ToArray(),
                                CreatedAt = r.CreatedAt
                            })
                    .ToList();

                return OutputResult<ICollection<UsersDto>>.Ok(usersDto);
            });
        }
    }
}