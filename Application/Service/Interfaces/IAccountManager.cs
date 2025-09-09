using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Account;
using backend.core.Application.Features;
using backend.core.Application.Features.Account;
using backend.core.Core.Common;
using backend.core.Core.Entities;
using Microsoft.AspNetCore.Mvc;
using static backend.core.Application.Features.Account.GetRefreshTokenQuery;

namespace backend.core.Application.Service.Interfaces
{
    public interface IAccountManager
    {
        Task<ActionResult> CreateAsync(CreateUserCommand model);
        Task<ActionResult> Login(LoginCommand model);
        Task<PaginatedResult<GetUserQueryResponse>> GetAsync(GetUserCommand request);
        Task<IActionResult> RefreshTokenAsync(RefreshTokenCommand request);
        Task<IActionResult> UpdateAsync(UpdateUserCommand request);
        Task<IActionResult> DeleteAsync(DeleteUserCommand request);
    }
}