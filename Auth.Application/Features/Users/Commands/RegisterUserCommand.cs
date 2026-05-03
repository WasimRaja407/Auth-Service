using Auth.Application.Common;
using Auth.Application.DTOs;
using MediatR;


namespace Auth.Application.Features.Users.Commands
{
    // Request (Command)
    public class RegisterUserCommand : IRequest<ApiResponse<object>>
    {
        public UserRegisterDto User { get; set; }
        public RegisterUserCommand(UserRegisterDto user) => User = user;
    }
}
