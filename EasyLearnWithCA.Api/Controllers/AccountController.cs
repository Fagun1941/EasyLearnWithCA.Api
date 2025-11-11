using EasyLearnWithCA.Application.Accounts.Commands;
using EasyLearnWithCA.Application.Accounts.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EasyLearnWithCA.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator) => _mediator = mediator;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var result = await _mediator.Send(new RegisterUserCommand(dto));
            return result.Succeeded ? Ok("User registered successfully") : BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginCommand command)
        {
            var success = await _mediator.Send(command);
            if (!success) return Unauthorized("Invalid email or password");

            return Ok("Login successful");
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _mediator.Send(new LogoutCommand());
            return Ok("Logout successful");
        }

        //[HttpPost("refresh")]
        //public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        //{
        //    var response = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken));
        //    return response == null ? Unauthorized("Invalid or expired refresh token") : Ok(response);
        //}


    }
}
