using FantaCazzo26.Data;
using FantaCazzo26.Services;
using FantaCazzo26.Services.Interfaces;
using FantaCazzo26.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Entity Framework + MySQL
builder.Services.AddDbContext<FantaCazzo26Context>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )));

// Dependency Injection
builder.Services.AddScoped<IPlayersService, PlayersService>();
builder.Services.AddScoped<ISquadsService, SquadsService>();
builder.Services.AddScoped<IAcquisitionService, AcquisitionService>();
builder.Services.Configure<AdminSettings>(builder.Configuration.GetSection("Admin"));

// Swagger (utile per testare le API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
    });
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();