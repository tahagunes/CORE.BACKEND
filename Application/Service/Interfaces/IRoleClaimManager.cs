using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Interfaces
{
    public interface IRoleClaimManager
    {
        Task<IActionResult> AddRoleClaimAsync(AddRoleClaimCommand request);
        Task<IActionResult> RemoveRoleClaimAsync(RemoveRoleClaimCommand request);
        Task<IActionResult> UpdateRoleClaimAsync(UpdateRoleClaimCommand request);

    }
}