using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.RoleClaim;
using backend.core.Application.Features.UserClaim;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Interfaces
{
    public interface IUserClaimManager
    {
        Task<IActionResult> AddUserClaimAsync(AddUserClaimCommand request);
        Task<IActionResult> RemoveUserClaimAsync(RemoveUserClaimCommand request);
        Task<IActionResult> UpdateUserClaimAsync(UpdateUserClaimCommand request);
    }
}