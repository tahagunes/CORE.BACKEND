using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service;
using backend.core.Application.Service.Interfaces;
using backend.core.Infrastructure.Data;
using backend.core.Infrastructure.Data.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Infrastructure.Repositories
{
    public class UserClaimRepository : IUserClaimRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public UserClaimRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<CustomUserClaim> AddUserClaimAsync(CustomUserClaim userClaim)
        {
            await _dbContext.UserClaims.AddAsync(userClaim);
            await _dbContext.SaveChangesAsync();
            return userClaim;
        }

        public async Task<CustomUserClaim?> GetUserClaimByIdAsync(Guid id)
        {
            var userClaim = await _dbContext.UserClaims
                .FirstOrDefaultAsync(uc => uc.Id == id);
            return userClaim;
        }

        public async Task<List<CustomUserClaim>> GetUserClaimByUserIdAsync(Guid userId)
        {
            var userClaims = await _dbContext.UserClaims
                .Where(uc => uc.UserId == userId)
                .ToListAsync();
            return userClaims;
        }

        public async Task<IActionResult> RemoveUserClaimAsync(CustomUserClaim userClaim)
        {
            _dbContext.UserClaims.Remove(userClaim);
            await _dbContext.SaveChangesAsync();
            return new OkObjectResult($"User claim with ID {userClaim.Id} removed successfully");
        }

        public async Task<IActionResult> UpdateUserClaimAsync(CustomUserClaim userClaim)
        {
            _dbContext.UserClaims.Update(userClaim);
            await _dbContext.SaveChangesAsync();
            return new OkObjectResult($"User claim with ID {userClaim.Id} updated successfully");
        }
    }
}