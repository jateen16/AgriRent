using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;
using AgricultureEquipmentRental.ViewModels.Review;

namespace AgricultureEquipmentRental.Controllers;

[Authorize]
public class ReviewController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBookingService _bookingService;

    public ReviewController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IBookingService bookingService)
    {
        _context = context;
        _userManager = userManager;
        _bookingService = bookingService;
    }

    [HttpGet]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<IActionResult> Create(int bookingId)
    {
        var booking = await _bookingService.GetByIdAsync(bookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (booking.Status != BookingStatus.Completed)
        {
            TempData["ErrorMessage"] = "You can only review equipment after completing the rental.";
            return RedirectToAction("Details", "Booking", new { id = bookingId });
        }

        bool alreadyReviewed = await _context.Reviews.AnyAsync(r => r.BookingId == bookingId);
        if (alreadyReviewed)
        {
            TempData["ErrorMessage"] = "You have already submitted a review for this booking.";
            return RedirectToAction("Details", "Booking", new { id = bookingId });
        }

        var model = new ReviewCreateViewModel
        {
            BookingId = booking.BookingId,
            EquipmentId = booking.EquipmentId,
            Booking = booking,
            Rating = 5
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Farmer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewCreateViewModel viewModel)
    {
        var booking = await _bookingService.GetByIdAsync(viewModel.BookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            viewModel.Booking = booking;
            return View(viewModel);
        }

        bool alreadyReviewed = await _context.Reviews.AnyAsync(r => r.BookingId == viewModel.BookingId);
        if (alreadyReviewed)
        {
            TempData["ErrorMessage"] = "You have already reviewed this booking.";
            return RedirectToAction("Details", "Booking", new { id = viewModel.BookingId });
        }

        var review = new Review
        {
            BookingId = viewModel.BookingId,
            EquipmentId = booking.EquipmentId,
            UserId = user.Id,
            Rating = viewModel.Rating,
            ReviewText = viewModel.ReviewText,
            IsApproved = true, // Auto-approved, but admin can moderate/delete from admin panel
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);

        // Notify Owner
        var notification = new Notification
        {
            UserId = booking.Owner.UserId,
            Title = "New Equipment Review Received!",
            Message = $"Farmer {user.FullName} left a {viewModel.Rating}-star review on '{booking.Equipment.EquipmentName}': \"{viewModel.ReviewText}\"",
            Type = NotificationType.BookingCompleted,
            ReferenceUrl = $"/Equipment/Details/{booking.EquipmentId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Thank you! Your review and feedback have been published.";
        return RedirectToAction("Details", "Equipment", new { id = booking.EquipmentId });
    }
}
