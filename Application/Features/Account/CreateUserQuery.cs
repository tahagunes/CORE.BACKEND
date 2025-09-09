
using MediatR;
using backend.core.Application.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace backend.core.Application.Features
{
    public class CreateUserCommand : IRequest<IActionResult>
    {
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }

    public class CreateUserQueryHandler : IRequestHandler<CreateUserCommand, IActionResult>
    {
        private readonly IAccountManager _accountManager;

        public CreateUserQueryHandler(IAccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async Task<IActionResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return await _accountManager.CreateAsync(request);
        }
    }
}