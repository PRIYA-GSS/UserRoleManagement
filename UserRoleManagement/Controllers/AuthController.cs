using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserRoleManagement.Models.DTOs;
using UserRoleManagement.Services;

namespace UserRoleManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        public AuthController(UserService userService)
        {
            _userService = userService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(Register dto)
        {
            return Ok(await _userService.RegisterUserAsync(dto));
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(Login dto)
        {
            return Ok(await _userService.LoginAsync(dto));
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
            => Ok(await _userService.GetAllUsersAsync());
    }
}
