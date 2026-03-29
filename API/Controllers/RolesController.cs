using MediatR;
using API.Common;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using Application.UseCases.Roles;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{
    [ApiController]
    [Route("api/roles")]
    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("All")]
        [Authorize(Policy = Permissions.Roles_Read_All)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetRolesQuery());

            return result.ToActionResult();
        }
    }
}