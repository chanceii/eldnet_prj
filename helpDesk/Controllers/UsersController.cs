using helpDesk.Data;
using helpDesk.Models;
using helpDesk.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace helpDesk.Controllers;

[Authorize(Roles = nameof(UserRole.Admin))]
public class UsersController : Controller
{
    private readonly HelpDeskStore _store;

    public UsersController(HelpDeskStore store)
    {
        _store = store;
    }

    public IActionResult Index(string? search, int page = 1)
    {
        ViewBag.Search = search;
        return View(_store.SearchUsers(search, page, PagedResult.DefaultPageSize));
    }

    public IActionResult NeedsAssistance(string? search, int page = 1)
    {
        ViewBag.Search = search;
        return View(_store.UsersWithOpenTickets(search, page, PagedResult.DefaultPageSize));
    }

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