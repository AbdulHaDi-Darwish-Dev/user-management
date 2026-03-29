using MediatR;
using API.Common;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using Application.UseCases.Users;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateUser")]
        [Authorize(Policy = Permissions.Users_Create)]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand request)
        {
            var result = await _mediator.Send(request);

            return result.ToActionResult();
        }

        [HttpGet("All")]
        [Authorize(Policy = Permissions.Users_Read_All)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());

            return result.ToActionResult();
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Users_Read_Own)]
        public async Task<IActionResult> GetUser(string id)
        {
            var query = new GetUserQuery(id);

            var result = await _mediator.Send(query);

            return result.ToActionResult();
        }
    }
}