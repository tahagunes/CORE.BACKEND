using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Account;
using backend.core.Application.Features.UserRole;
using backend.core.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Interfaces
{
    public interface IUserRoleClaimManager
    {
        Task<IActionResult> AddUserRoleAsync(AddUserRoleCommand request);
        Task<PaginatedResult<GetUserRoleClaimQueryResponse>> GetAsync(GetUserRoleCommand request);
        Task<IActionResult> RemoveUserRoleAsync(RemoveUserRoleCommand request);
    }
}