using MediatR;
using API.Common;
using Microsoft.AspNetCore.Mvc;
using Application.Authorization;
using Application.UseCases.Permission;
using Microsoft.AspNetCore.Authorization;

namespace API.Controllers
{

    [ApiController]
    [Route("api/permissions")]
    public class PermissionsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("All")]
        [Authorize(Policy = Permissions.Permissions_Read_All)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetPermissionsQuery());

            return result.ToActionResult();
        }
    }
}