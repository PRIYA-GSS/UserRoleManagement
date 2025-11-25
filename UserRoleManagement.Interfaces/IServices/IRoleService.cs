using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserRoleManagement.Models.DTOs;

namespace UserRoleManagement.Interfaces.IServices
{
    public interface IRoleService
    {
        Task<string> CreateRoleAsync(string roleName);
        Task<string> AddRoleToUserAsync(Role dto);
    }
}
