using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UserRoleManagement.DataAccess.Entities;
namespace UserRoleManagement.DataAccess.Context
{
    public class AppDbContext: IdentityDbContext<CustomUser,IdentityRole,string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<CustomUser> CustomUsers { get; set; }
    }
}
