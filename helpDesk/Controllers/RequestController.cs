using helpDesk.Data;
using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace helpDesk.Controllers;

[AllowAnonymous]
public class RequestController : Controller
{
    private readonly RequestStore _requests;
    public RequestController(RequestStore requests) => _requests = requests;

    public IActionResult Index() => View(new RequestForm());
    public IActionResult Done() => View();
    public IActionResult Status() => View();

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("public")]
    public IActionResult Index(RequestForm form)
    {
        if (!string.IsNullOrEmpty(form.Website)) return RedirectToAction(nameof(Done));
        if (ModelState.IsValid && _requests.HasPending(form.Email.Trim()))
            ModelState.AddModelError(nameof(form.Email), "You already have a pending request.");
        if (!ModelState.IsValid) return View(form);

        TempData["Code"] = Codes.ForRequest(_requests.Add(form).Id);
        return RedirectToAction(nameof(Done));
    }

    [HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("public")]
    public IActionResult Status(string? code, string? email)
    {
        var r = Codes.TryParseRequest(code, out var id) ? _requests.Find(id) : null;
        if (r is null || !string.Equals(r.Email, email?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            ViewBag.Error = "No request matches that code and email.";
            return View();
        }
        return View(r);
    }
}