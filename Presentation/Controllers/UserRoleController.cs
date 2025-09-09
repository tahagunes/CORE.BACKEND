using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.UserRole;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserRoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserRoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get-user-role")]
        [Authorize]
        public async Task<IActionResult> GetAllUserRoles([FromQuery] GetUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("add")]
        [Authorize]
        public async Task<IActionResult> AddUserRole([FromBody] AddUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }

        [HttpPost("remove")]
        [Authorize]
        public async Task<IActionResult> RemoveUserRole([FromBody] RemoveUserRoleCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}