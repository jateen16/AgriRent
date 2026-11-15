using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Controllers;

[Authorize]
public class NotificationController : Controller
{
    private readonly INotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationController(
        INotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        _notificationService = notificationService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var notifications = await _notificationService.GetUserNotificationsAsync(user.Id);
        return View(notifications);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetUnreadCount()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Json(0);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(0);

        var count = await _notificationService.GetUnreadCountAsync(user.Id);
        return Json(count);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id, string? returnUrl)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        await _notificationService.MarkAsReadAsync(id, user.Id);

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        await _notificationService.MarkAllAsReadAsync(user.Id);
        TempData["SuccessMessage"] = "All notifications marked as read.";
        return RedirectToAction(nameof(Index));
    }
}
