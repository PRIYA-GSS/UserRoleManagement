using Microsoft.AspNetCore.Identity;
using UserRoleManagement.DataAccess.Entities;
using UserRoleManagement.Interfaces.IServices;
using UserRoleManagement.Models.DTOs;
namespace UserRoleManagement.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<CustomUser> _manager;
        private readonly SignInManager<CustomUser> _SignInmanager;
        public UserService(UserManager<CustomUser> manager, SignInManager<CustomUser> SignInmanager)
        {
            _manager = manager;
            _SignInmanager = SignInmanager;
        }
        public async Task<string> RegisterUserAsync(Register dto)
        {
            CustomUser user = new CustomUser
            {
                UserName = dto.UserName,
                FullName = dto.FullName,
                Email = dto.Email
            };
            var result = await _manager.CreateAsync(user, dto.Password);
            return result.Succeeded ? "User registered successfully" : string.Join(",", result.Errors.Select(e => e.Description));
        }
        public async Task<string> LoginAsync(Login dto)
        {
            var result = await _SignInmanager.PasswordSignInAsync(dto.UserName, dto.Password, false, false);
            return result.Succeeded ? "Login Successfull" : "Invalid Credentials";

        }
        public async Task<List<CustomUser>> GetAllUsersAsync()
        {
            var users = _manager.Users.ToList();
            return users;
        }
    }
}
