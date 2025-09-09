using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.RoleClaim
{
    public class UpdateRoleClaimCommand : IRequest<IActionResult>

    {
        public Guid Id { get; set; }
        public Guid RoleId { get; set; }
        public required string ClaimType { get; set; }
        public required string ClaimValue { get; set; }
    }
    public class UpdateRoleClaimCommandHandler : IRequestHandler<UpdateRoleClaimCommand, IActionResult>
    {
        private readonly IRoleClaimManager _roleClaimManager;
        public UpdateRoleClaimCommandHandler(IRoleClaimManager roleClaimManager)
        {
            _roleClaimManager = roleClaimManager;
        }
        public async Task<IActionResult> Handle(UpdateRoleClaimCommand request, CancellationToken cancellationToken)
        {
            return await _roleClaimManager.UpdateRoleClaimAsync(request);
        }
    }

}