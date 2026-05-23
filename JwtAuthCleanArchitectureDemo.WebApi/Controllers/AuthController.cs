using JwtAuthCleanArchitectureDemo.Application.Users.AuthenticateUser;
using JwtAuthCleanArchitectureDemo.Application.Users.RegisterUser;

using LiteBus.Commands.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtAuthCleanArchitectureDemo.Web.API
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(
        ICommandMediator commandMediator) : ControllerBase
    { 
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
        {
            await commandMediator.SendAsync(
                new RegisterUserCommand(
                    request.Email, 
                    request.FirstName,
                    request.LastName,
                    request.Password));

            return Ok();
        }

        [HttpPost("login")]
        public async Task<AuthenticateUserDto> Login(LoginUserRequest request)
        {
            return await commandMediator.SendAsync(
                new AuthenticateUserCommand(
                    request.Email, 
                    request.Password));
        }

        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("You are authenticated");
        }
    }
}
