using Microsoft.AspNetCore.Mvc;
using Test_Calendar.DTOs;
using Test_Calendar.Services;
using Microsoft.AspNetCore.Authorization;

namespace Test_Calendar.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(UserResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Register([FromBody] UserCreateDto userCreateDto)
        {
            try
            {
                var user = await _userService.RegisterAsync(userCreateDto);
                return CreatedAtAction(nameof(Register), user);
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Registration failed",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(TokenResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Login([FromBody] UserLoginDto userLoginDto)
        {
            try
            {
                var tokenResponse = await _userService.LoginAsync(userLoginDto);
                return Ok(tokenResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Login failed",
                    Detail = ex.Message,
                    Status = 401
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Login failed",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(TokenResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                var tokenResponse = await _userService.RefreshTokenAsync(refreshToken);
                return Ok(tokenResponse);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ProblemDetails
                {
                    Title = "Token refresh failed",
                    Detail = ex.Message,
                    Status = 401
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Token refresh failed",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }
    }
}