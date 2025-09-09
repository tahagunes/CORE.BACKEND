using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Features.UserRole;
using backend.core.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace backend.core.Application.Service.Interfaces
{
    public interface IUserRoleClaimRepository
    {
        Task<bool> AddUserRole(Guid userId, Guid roleId);
        Task<bool> RemoveUserRole(Guid userId, Guid roleId);
        Task<List<UserRole>> GetUserRoles(GetUserRoleCommand request);
        Task<List<UserRole>> GetRolesByUserId(Guid userId);

    }
}