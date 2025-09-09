using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Account
{
    public class GetRefreshTokenQuery
    {
        public class RefreshTokenCommand : PaginationRequest, IRequest<IActionResult>
        {
            public required string AccessToken { get; set; }
            public required string RefreshToken { get; set; }
        }
        public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, IActionResult>
        {
            private readonly IAccountManager _accountManager;
            public RefreshTokenCommandHandler(IAccountManager accountManager)
            {
                _accountManager = accountManager;
            }
            public async Task<IActionResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
            {
                return await _accountManager.RefreshTokenAsync(request);
            }
        }
    }
}