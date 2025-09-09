using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Account;
using backend.core.Application.Features;
using backend.core.Application.Features.Account;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using backend.core.Core.Entities;
using backend.core.Core.Interfaces;
using backend.core.Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.core.Application.Service.Managers
{
    public class AccountManager : IAccountManager
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ApplicationDbContext _context;
        public AccountManager(IConfiguration configuration, UserManager<AppUser> userManager, ITokenService tokenService, SignInManager<AppUser> signInManager,
            ApplicationDbContext context)
        {
            _configuration = configuration;
            _tokenService = tokenService;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }


        public async Task<ActionResult> Login(LoginCommand model)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == model.UserName);
            if (user == null)
                return new UnauthorizedObjectResult("Invalid password or username!");

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return new UnauthorizedObjectResult("Invalid password or username!");

            var accessToken = _tokenService.CreateToken(user);

            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenExpireDate = DateTime.UtcNow.AddDays(7);

            await _userManager.SetAuthenticationTokenAsync(user,
                loginProvider: _configuration["Jwt:LoginProvider"] ?? string.Empty,
                tokenName: "RefreshToken",
                tokenValue: refreshToken);

            return new OkObjectResult(new LoginUserQueryResponse
            {
                UserName = user.UserName,
                Email = user.Email,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        public async Task<ActionResult> CreateAsync(CreateUserCommand model)
        {
            var appUser = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email
            };

            // Check if the user already exists
            var existingUser = await _userManager.FindByNameAsync(model.UserName);
            if (existingUser != null)
            {
                return new BadRequestObjectResult("User already exists");
            }
            // Check if the email already exists
            var existingEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingEmail != null)
            {
                return new BadRequestObjectResult("Email already exists");
            }

            // First create the user
            var result = await _userManager.CreateAsync(appUser, model.Password);
            if (!result.Succeeded)
            {
                return new ObjectResult(result.Errors) { StatusCode = 500 };
            }

            // Get a fresh instance of the user from the database
            var createdUser = await _userManager.FindByNameAsync(model.UserName);
            if (createdUser == null)
            {
                return new ObjectResult("User was created but cannot be found") { StatusCode = 500 };
            }

            // Save changes to ensure user is persisted
            await _context.SaveChangesAsync();

            // Now add the role to the user
            var roleResult = await _userManager.AddToRoleAsync(createdUser, "User");
            if (!roleResult.Succeeded)
            {
                return new ObjectResult(roleResult.Errors) { StatusCode = 500 };
            }

            return new OkResult();
        }

        public async Task<PaginatedResult<GetUserQueryResponse>> GetAsync(GetUserCommand request)
        {
            var query = _userManager.Users.AsQueryable();

            // Apply ID filter only if request.Id is not empty
            if (request.Id.HasValue)
                query = query.Where(x => x.Id == request.Id);

            // Apply name filter if provided
            if (!string.IsNullOrEmpty(request.UserName))
                query = query.Where(x => x.UserName != null && x.UserName.Contains(request.UserName));

            // Apply email filter if provided
            if (!string.IsNullOrEmpty(request.Email))
                query = query.Where(x => x.Email != null && x.Email.Contains(request.Email));

            if (request.IsDecsending)
            {
                query = query.OrderByDescending(x => x.CreatedAt);
            }
            else
            {
                query = query.OrderBy(x => x.CreatedAt);
            }

            // Get total count first for pagination metadata
            var totalCount = await query.CountAsync();

            // Apply pagination directly to the database query
            var users = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Map to DTOs
            var userDtos = users.Select(user => new GetUserQueryResponse
            {
                Id = user.Id,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
            }).ToList();

            return new PaginatedResult<GetUserQueryResponse>(
                userDtos,
                totalCount,
                request.PageNumber,
                request.PageSize
            );
        }

        public async Task<IActionResult> RefreshTokenAsync(GetRefreshTokenQuery.RefreshTokenCommand request)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
            var email = principal?.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
                return new UnauthorizedObjectResult("access token is invalid");

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new UnauthorizedObjectResult("user not found");

            var tokenEntry = await _context.Set<IdentityUserToken<Guid>>()
                .FirstOrDefaultAsync(x =>
                    x.UserId == user.Id &&
                    x.LoginProvider == _configuration["Jwt:LoginProvider"] &&
                    x.Name == "RefreshToken" &&
                    x.Value == request.RefreshToken);

            if (tokenEntry == null)
                return new UnauthorizedObjectResult("refresh token is invalid");

            var newAccessToken = _tokenService.CreateToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            tokenEntry.Value = newRefreshToken;
            await _context.SaveChangesAsync();

            return new OkObjectResult(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken
            });
        }

        public Task<IActionResult> UpdateAsync(UpdateUserCommand request)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == request.UserId);
            if (user == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("User not found"));
            }

            user.UserName = request.UserName;
            user.Email = request.Email;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                var passwordHash = _userManager.PasswordHasher.HashPassword(user, request.Password);
                user.PasswordHash = passwordHash;
            }

            var result = _userManager.UpdateAsync(user).Result;
            if (result.Succeeded)
            {
                return Task.FromResult<IActionResult>(new OkObjectResult("User updated successfully"));
            }
            else
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult(result.Errors));
            }
        }

        public Task<IActionResult> DeleteAsync(DeleteUserCommand request)
        {
            var user = _userManager.Users.FirstOrDefault(x => x.Id == request.UserId);
            if (user == null)
            {
                return Task.FromResult<IActionResult>(new NotFoundObjectResult("User not found"));
            }

            var result = _userManager.DeleteAsync(user).Result;
            if (result.Succeeded)
            {
                return Task.FromResult<IActionResult>(new OkObjectResult("User deleted successfully"));
            }
            else
            {
                return Task.FromResult<IActionResult>(new BadRequestObjectResult(result.Errors));
            }
        }
    }
}