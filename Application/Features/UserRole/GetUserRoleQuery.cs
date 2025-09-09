using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.UserRole
{
    public class GetUserRoleCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? UserId { get; set; }
        public Guid? RoleId { get; set; }
        public string? UserName { get; set; }
        public string? RoleName { get; set; }
    }
    public class GetUserRoleCommandHandler : IRequestHandler<GetUserRoleCommand, IActionResult>
    {
        private readonly IUserRoleClaimManager _userRoleClaimManager;

        public GetUserRoleCommandHandler(IUserRoleClaimManager userRoleManager)
        {
            _userRoleClaimManager = userRoleManager;
        }

        public async Task<IActionResult> Handle(GetUserRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _userRoleClaimManager.GetAsync(request);
            return new OkObjectResult(result);
        }
    }
}