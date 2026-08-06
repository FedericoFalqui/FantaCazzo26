using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace FantaCazzo26.Controllers;

public class GuestController : Controller
{
    public async Task<IActionResult> Index()
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, "Guest"),
            new Claim(ClaimTypes.Role, "Guest")
        };


        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );


        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity)
        );
        return RedirectToAction("Index", "Dashboard");
    }
}