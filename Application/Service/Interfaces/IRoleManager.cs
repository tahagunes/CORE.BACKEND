using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Role;
using backend.core.Application.Features.Account;
using backend.core.Application.Features.Role;
using backend.core.Core.Common;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Service.Interfaces
{
    public interface IRoleManager
    {
        Task<IActionResult> CreateAsync(CreateRoleCommand request);
        Task<IActionResult> UpdateAsync(UpdateRoleCommand request);
        Task<IActionResult> DeleteAsync(DeleteRoleCommand request);
        Task<PaginatedResult<GetRoleQueryResponse>> GetAsync(GetRoleCommand request);

    }
}