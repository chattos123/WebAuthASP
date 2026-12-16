using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplicationTest.Models;
using WebApplicationTest.Services;

namespace WebApplicationTest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(AuthService authService) : ControllerBase
    {
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterModel model, CancellationToken cancellationToken)
        {
            var result = await authService.RegisterAsync(model, cancellationToken);
            if (!result.Success)
            {
                return Conflict(new { message = result.Error });
            }

            return StatusCode(StatusCodes.Status201Created, new { message = "User registered successfully." });
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel model, CancellationToken cancellationToken)
        {
            var result = await authService.LoginAsync(model, cancellationToken);
            if (!result.Success)
            {
                return Unauthorized(new { message = result.Error });
            }

            return Ok(new { token = result.Token });
        }
    }
}