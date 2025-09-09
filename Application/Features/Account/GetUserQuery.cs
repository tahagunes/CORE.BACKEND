using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.DTOs.Account;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using backend.core.Core.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Account
{
    public class GetUserCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }

    }
    public class GetUserCommandHandler : IRequestHandler<GetUserCommand, IActionResult>
    {
        private readonly IAccountManager _accountManager;
        public GetUserCommandHandler(IAccountManager accountManager)
        {
            _accountManager = accountManager;
        }
        public async Task<IActionResult> Handle(GetUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _accountManager.GetAsync(request);
            return new OkObjectResult(result);
        }
    }
}