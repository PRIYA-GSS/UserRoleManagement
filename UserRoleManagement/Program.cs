using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserRoleManagement.DataAccess.Context;
using UserRoleManagement.DataAccess.Entities;
using UserRoleManagement.Interfaces.IServices;
using UserRoleManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//db
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//identitydb
builder.Services.AddIdentity<CustomUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.AddHttpContextAccessor();
//MANAGERS AND Services


builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IRoleService,RoleService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
