using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UserRoleManagement.DataAccess.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace UserRoleManagement.Managers
{
    public class CustomRoleManager
    {
        private readonly RoleManager<IdentityRole> _rolemanager;
        private readonly UserManager<CustomUser> _usermanager;
        private readonly SignInManager<CustomUser> _signInmanager;
        public CustomRoleManager(RoleManager<IdentityRole> rolemanager, UserManager<CustomUser> usermanager, SignInManager<CustomUser> signInmanager)
        {
            _rolemanager = rolemanager;
            _usermanager = usermanager;
            _signInmanager = signInmanager;
        }
        public async Task<IdentityResult> CreateRoleAsync(string roleName)
        {
           return await _rolemanager.CreateAsync(new IdentityRole(roleName));
        }
        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _rolemanager.RoleExistsAsync(roleName);
        }
    }
}
