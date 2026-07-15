using SmartSocietyManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using SmartSocietyManagementSystem.Data;
using SmartSocietyManagementSystem.Interfaces;
using SmartSocietyManagementSystem.Repositories;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("HASH: " + SmartSocietyManagementSystem.Helpers.PasswordHasherHelper.HashPassword("Security@123"));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IFlatRepository, FlatRepository>();

builder.Services.AddScoped<IResidentRepository, ResidentRepository>();

builder.Services.AddScoped<IVisitorRepository, VisitorRepository>();

builder.Services.AddScoped<IComplaintRepository, ComplaintRepository>();

builder.Services.AddScoped<INoticeRepository, NoticeRepository>();

builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddScoped<IMaintenanceRepository, MaintenanceRepository>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();