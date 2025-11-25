using Microsoft.AspNetCore.Identity;
using UserRoleManagement.DataAccess.Entities;
using UserRoleManagement.Interfaces.IManagers;

namespace UserRoleManagement.Managers
{
    public class CustomUserManager : IUserManager
    {
        private readonly UserManager<CustomUser> _usermanager;
        private readonly SignInManager<CustomUser> _signInManager;
        private readonly RoleManager<CustomUser> _rolemanager;

        public CustomUserManager(UserManager<CustomUser> usermanager, SignInManager<CustomUser> signInManager, RoleManager<CustomUser> rolemanager)
        {
            _usermanager = usermanager;
            _signInManager = signInManager;
            _rolemanager = rolemanager;
        }
        public async Task<IdentityResult> CreateUserAsync(CustomUser user, string password)
        {
            return await _usermanager.CreateAsync(user, password);


        }
        public async Task<SignInResult> PasswordSignInAsync(string username, string password)
        {
            return await _signInManager.PasswordSignInAsync(username, password, false, false);
        }
        public async Task<CustomUser> FindByNameAsync(string username)
        {
            return await _usermanager.FindByNameAsync(username);
        }
        public async Task AddToRoleAsync(CustomUser user, string role)
        {
            await _usermanager.AddToRoleAsync(user, role);
        }
        public async Task<List<CustomUser>> GetAllUsersAsync()
        {
            var users = _usermanager.Users.ToList();
            return users;
        }
    }
}
