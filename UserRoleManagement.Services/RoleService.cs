using Microsoft.AspNetCore.Identity;
using UserRoleManagement.DataAccess.Entities;
using UserRoleManagement.Interfaces.IServices;
using UserRoleManagement.Models.DTOs;
namespace UserRoleManagement.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _rolemanager;
        private readonly UserManager<CustomUser> _usermanager;

        public RoleService(RoleManager<IdentityRole> rolemanager, UserManager<CustomUser> usermanager)
        {
            _rolemanager = rolemanager;
            _usermanager = usermanager;
        }
        public async Task<string> CreateRoleAsync(string roleName)
        {
            var result = await _rolemanager.CreateAsync(new IdentityRole(roleName));
            return result.Succeeded ? "Role created successfully" : string.Join(",", result.Errors.Select(e => e.Description));
        }
        public async Task<string> AddRoleToUserAsync(Role dto)
        {
            var user = await _usermanager.FindByNameAsync(dto.UserName);
            if (user == null) return "User not found";
            var result = _usermanager.AddToRoleAsync(user, dto.RoleName);
            return "role added to user";
        }
    }
}
