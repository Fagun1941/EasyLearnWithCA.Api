using EasyLearnWithCA.Application.Accounts.Commands;
using EasyLearnWithCA.Application.Accounts.DTOs;
using MediatR;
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

        //[HttpPost("login")]
        //public async Task<IActionResult> Login(LoginDTO dto)
        //{
        //    var response = await _mediator.Send(new LoginUserCommand(dto));
        //    return response == null ? Unauthorized("Invalid credentials") : Ok(response);
        //}

        //[HttpPost("logout")]
        //public async Task<IActionResult> Logout([FromHeader(Name = "X-Refresh-Token")] string refreshToken)
        //{
        //    var accessToken = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        //    await _mediator.Send(new LogoutUserCommand(accessToken, refreshToken));
        //    return Ok(new { message = "User logged out successfully" });
        //}

        //[HttpPost("refresh")]
        //public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        //{
        //    var response = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken));
        //    return response == null ? Unauthorized("Invalid or expired refresh token") : Ok(response);
        //}


    }
}
