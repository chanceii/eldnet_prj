using helpDesk.Data;
using helpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace helpDesk.Controllers;

[Authorize(Roles = "Technician,Admin")]
public class RequestsController : Controller
{
    private readonly RequestStore _requests;
    public RequestsController(RequestStore requests) => _requests = requests;

    public IActionResult Index(int page = 1) => View(_requests.List(page));

    public IActionResult Review(int id) =>
        _requests.Find(id) is { } r ? View(r) : NotFound();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Convert(int id, TicketPriority priority) =>
        Back(id, Enum.IsDefined(priority)
            ? _requests.Convert(id, priority, User.UserId()) : "Invalid priority.");

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Reject(int id, string? reason) =>
        Back(id, _requests.Reject(id, reason, User.UserId()));

    private IActionResult Back(int id, string? error)
    {
        if (error != null) TempData["Error"] = error;
        return RedirectToAction(nameof(Review), new { id });
    }
}