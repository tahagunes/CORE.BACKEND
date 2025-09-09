using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.RoleClaim
{
    public class RemoveUserClaimCommand : IRequest<IActionResult>
    {
        public Guid UserId { get; set; }
    }
    public class RemoveUserClaimCommandHandler : IRequestHandler<RemoveUserClaimCommand, IActionResult>
    {
        private readonly IUserClaimManager _userClaimManager;

        public RemoveUserClaimCommandHandler(IUserClaimManager userClaimManager)
        {
            _userClaimManager = userClaimManager;
        }

        public async Task<IActionResult> Handle(RemoveUserClaimCommand request, CancellationToken cancellationToken)
        {
            return await _userClaimManager.RemoveUserClaimAsync(request);
        }
    }
}