using Auth.Application.Common;
using Auth.Application.Interfaces;
using MediatR;

namespace Auth.Application.Features.Users.Commands
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, ApiResponse<object>>
    {
        private readonly IUserRepository _repo;
        public RegisterUserCommandHandler(IUserRepository repo) { _repo = repo; }


        public async Task<ApiResponse<object>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // Encrypt password before passing to Infrastructure
            request.User.Password = BCrypt.Net.BCrypt.HashPassword(request.User.Password);
            return await _repo.RegisterUserAsync(request.User);
        }
    }
}
