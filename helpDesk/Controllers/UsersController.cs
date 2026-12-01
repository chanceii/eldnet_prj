using helpDesk.Data;
using helpDesk.Models;
using Microsoft.AspNetCore.Mvc;

namespace helpDesk.Controllers;

public class UsersController : Controller
{
    private readonly HelpDeskStore _store;

    public UsersController(HelpDeskStore store)
    {
        _store = store;
        _store.HydrateNavigation();
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        var users = _store.Users.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            users = users.Where(u =>
                u.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                u.Department.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return View(users.OrderBy(u => u.FullName).ToList());
    }

    public IActionResult Create()
    {
        return View(new AppUser());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AppUser user)
    {
        if (!ModelState.IsValid)
            return View(user);

        _store.AddUser(user);
        return RedirectToAction(nameof(Index));
    }
}