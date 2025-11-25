using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using UserRoleManagement.Models.DTOs;
using UserRoleManagement.DataAccess.Entities;
namespace UserRoleManagement.Interfaces.IServices
{
    public interface IUserService
    {
        Task<string> RegisterUserAsync(Register dto);
        Task<string> LoginAsync(Login dto);
        Task<List<CustomUser>> GetAllUsersAsync();

    }
}
