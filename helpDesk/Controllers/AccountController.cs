using System.Security.Claims;
using helpDesk.Data;
using helpDesk.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace helpDesk.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly HelpDeskDbContext _db;

    public AccountController(HelpDeskDbContext db) => _db = db;

    public IActionResult SignIn(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(string? email, string? returnUrl)
    {
        var e = email?.Trim() ?? "";
        var user = _db.Users.FirstOrDefault(u => u.Email == e);

        if (user is null || !user.IsActive || user.Role == UserRole.Guest)
        {
            ViewBag.ReturnUrl = returnUrl;
            ViewBag.Error = "This email is not registered.";
            return View();
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ActionName("SignOut")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(SignIn));
    }

    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }
}