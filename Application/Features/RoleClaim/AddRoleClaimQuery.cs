using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.RoleClaim
{
    public class AddRoleClaimCommand : IRequest<IActionResult>
    {
        public required Guid RoleId { get; set; }
        public required string ClaimType { get; set; }
        public required string ClaimValue { get; set; }
    }

    public class AddRoleClaimCommandHandler : IRequestHandler<AddRoleClaimCommand, IActionResult>
    {
        private readonly IRoleClaimManager _roleClaimManager;

        public AddRoleClaimCommandHandler(IRoleClaimManager roleClaimManager)
        {
            _roleClaimManager = roleClaimManager;
        }

        public async Task<IActionResult> Handle(AddRoleClaimCommand request, CancellationToken cancellationToken)
        {
            return await _roleClaimManager.AddRoleClaimAsync(request);
        }
    }
}