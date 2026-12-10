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

    public IActionResult NeedsAssistance() => View(_store.UsersWithOpenTickets());

    public IActionResult Create() => View(new AppUser());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(AppUser user)
    {
        ValidateEmailUnique(user);
        if (!ModelState.IsValid)
            return View(user);

        _store.AddUser(user);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var user = _store.Users.FirstOrDefault(u => u.Id == id);
        return user is null ? NotFound() : View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, AppUser user)
    {
        user.Id = id;
        ValidateEmailUnique(user);
        if (!ModelState.IsValid)
            return View(user);

        return _store.UpdateUser(user) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    private void ValidateEmailUnique(AppUser user)
    {
        // Email can be null here when the field was left empty; [Required] handles that case
        if (!string.IsNullOrWhiteSpace(user.Email) && _store.EmailExists(user.Email, user.Id))
            ModelState.AddModelError(nameof(AppUser.Email), "A user with this email already exists.");
    }
}