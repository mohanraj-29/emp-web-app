using Microsoft.EntityFrameworkCore;
using Emp_Web_App.Models; // Ensure this is included

var builder = WebApplication.CreateBuilder(args);

// Add the UserService to the dependency injection container
builder.Services.AddScoped<UserService>();

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "user",
    pattern: "{controller=User}/{action=ListUsers}/{id?}");

app.Run();
