using Auth.Application.DTOs;
using Auth.Application.Features.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var response = await _mediator.Send(new RegisterUserCommand(dto));
            return StatusCode(response.StatusCode, response);
        }
    }
}
