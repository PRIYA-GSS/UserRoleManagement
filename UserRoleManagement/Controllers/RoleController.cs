using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserRoleManagement.Services;
using UserRoleManagement.Models.DTOs;
namespace UserRoleManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly RoleService _roleService;
        public RoleController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateRole([FromBody] string roleName)
                    => Ok(await _roleService.CreateRoleAsync(roleName));

        [HttpPost("add-to-user")]
        public async Task<IActionResult> AddRoleToUser(Role dto)
            => Ok(await _roleService.AddRoleToUserAsync(dto));



    }
}
