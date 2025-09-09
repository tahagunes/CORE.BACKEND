using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.UserRole
{
    public class RemoveUserRoleCommand : IRequest<IActionResult>
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
    }
    public class RemoveUserRoleCommandHandler : IRequestHandler<RemoveUserRoleCommand, IActionResult>
    {
        private readonly IUserRoleClaimManager _userRoleClaimManager;
        public RemoveUserRoleCommandHandler(IUserRoleClaimManager userRoleClaimManager)
        {
            _userRoleClaimManager = userRoleClaimManager;
        }
        public async Task<IActionResult> Handle(RemoveUserRoleCommand request, CancellationToken cancellationToken)
        {
            return await _userRoleClaimManager.RemoveUserRoleAsync(request);
        }
    }
}