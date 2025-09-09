using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.core.Application.Service.Interfaces;
using backend.core.Core.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features.Role
{
    public class GetRoleCommand : PaginationRequest, IRequest<IActionResult>
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? NormalizedName { get; set; }
    }
    public class GetRoleCommandHandler : IRequestHandler<GetRoleCommand, IActionResult>
    {
        private readonly IRoleManager _roleManager;

        public GetRoleCommandHandler(IRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Handle(GetRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _roleManager.GetAsync(request);
            return new OkObjectResult(result);
        }
    }

}