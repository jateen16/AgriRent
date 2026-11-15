using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;
using AgricultureEquipmentRental.ViewModels.Owner;
using AgricultureEquipmentRental.ViewModels.QR;

namespace AgricultureEquipmentRental.Controllers;

[Authorize(Roles = "Owner,Organization")]
public class OwnerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEquipmentService _equipmentService;
    private readonly IBookingService _bookingService;

    public OwnerController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEquipmentService equipmentService,
        IBookingService bookingService)
    {
        _context = context;
        _userManager = userManager;
        _equipmentService = equipmentService;
        _bookingService = bookingService;
    }

    private async Task<EquipmentOwner?> GetCurrentOwnerAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;

        var owner = await _context.EquipmentOwners
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.UserId == user.Id);

        if (owner == null)
        {
            // Auto-create owner record if role exists but record doesn't
            var isOrg = User.IsInRole("Organization");
            owner = new EquipmentOwner
            {
                UserId = user.Id,
                OwnerType = isOrg ? OwnerType.GovernmentCHC : OwnerType.PrivateOwner,
                Description = $"{user.FullName}'s Rental Center",
                VerificationStatus = VerificationStatus.Approved,
                AutoApproveBookings = isOrg,
                CreatedAt = DateTime.UtcNow
            };
            _context.EquipmentOwners.Add(owner);
            await _context.SaveChangesAsync();
        }

        return owner;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        await _bookingService.SyncBookingStatusesAsync();
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var equipment = await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Where(e => e.OwnerId == owner.OwnerId)
            .ToListAsync();

        var bookings = await _context.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Farmer)
            .Where(b => b.OwnerId == owner.OwnerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var completedBookings = bookings.Where(b => b.Status == BookingStatus.Completed).ToList();
        var currentMonth = DateTime.UtcNow.Month;
        var currentYear = DateTime.UtcNow.Year;

        var model = new OwnerDashboardViewModel
        {
            Owner = owner,
            TotalEquipment = equipment.Count,
            PendingEquipment = equipment.Count(e => e.VerificationStatus == VerificationStatus.Pending),
            NewBookingRequests = bookings.Count(b => b.Status == BookingStatus.Pending),
            ActiveRentals = bookings.Count(b => b.Status == BookingStatus.InUse || b.Status == BookingStatus.PickedUp),
            CompletedRentals = completedBookings.Count,
            TotalEarnings = completedBookings.Sum(b => b.SubTotal + b.AdditionalCharges),
            MonthlyEarnings = completedBookings
                .Where(b => b.CreatedAt.Month == currentMonth && b.CreatedAt.Year == currentYear)
                .Sum(b => b.SubTotal + b.AdditionalCharges),
            RecentBookings = bookings.Take(5).ToList(),
            MyEquipment = equipment.Take(4).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Register()
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var model = new OwnerRegistrationViewModel
        {
            OwnerId = owner.OwnerId,
            OwnerType = owner.OwnerType,
            OrganizationName = owner.OrganizationName,
            GovRegistrationNumber = owner.GovRegistrationNumber,
            Description = owner.Description,
            AutoApproveBookings = owner.AutoApproveBookings
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(OwnerRegistrationViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var owner = await _context.EquipmentOwners.FindAsync(model.OwnerId);
        if (owner == null) return NotFound();

        owner.OwnerType = model.OwnerType;
        owner.OrganizationName = model.OrganizationName;
        owner.GovRegistrationNumber = model.GovRegistrationNumber;
        owner.Description = model.Description;
        owner.AutoApproveBookings = model.AutoApproveBookings;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Owner profile updated successfully.";
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpGet]
    public async Task<IActionResult> BookingRequests(string? status)
    {
        await _bookingService.SyncBookingStatusesAsync();
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var query = _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Images)
            .Include(b => b.Farmer)
            .Where(b => b.OwnerId == owner.OwnerId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, out var bookingStatus))
        {
            query = query.Where(b => b.Status == bookingStatus);
        }

        var bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();
        ViewBag.CurrentStatusFilter = status;
        return View(bookings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveBooking(int id)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .FirstOrDefaultAsync(b => b.BookingId == id && b.OwnerId == owner.OwnerId);

        if (booking == null) return NotFound();

        if (booking.Status != BookingStatus.Pending)
        {
            TempData["ErrorMessage"] = "Only pending bookings can be approved.";
            return RedirectToAction(nameof(BookingRequests));
        }

        booking.Status = BookingStatus.PaymentPending;
        booking.UpdatedAt = DateTime.UtcNow;

        // Notification to farmer
        var notification = new Notification
        {
            UserId = booking.FarmerId,
            Title = "Booking Approved!",
            Message = $"Your booking request for '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}) was approved. Please proceed to payment to confirm.",
            Type = NotificationType.BookingApproved,
            ReferenceUrl = $"/Payment/Checkout/{booking.BookingId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking approved successfully. Farmer notified to proceed with payment.";
        return RedirectToAction(nameof(BookingRequests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectBooking(int id, string rejectionReason)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .FirstOrDefaultAsync(b => b.BookingId == id && b.OwnerId == owner.OwnerId);

        if (booking == null) return NotFound();

        if (booking.Status != BookingStatus.Pending)
        {
            TempData["ErrorMessage"] = "Only pending bookings can be rejected.";
            return RedirectToAction(nameof(BookingRequests));
        }

        booking.Status = BookingStatus.Rejected;
        booking.RejectionReason = rejectionReason;
        booking.UpdatedAt = DateTime.UtcNow;

        // Notification to farmer
        var notification = new Notification
        {
            UserId = booking.FarmerId,
            Title = "Booking Rejected",
            Message = $"Your booking request for '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}) was rejected. Reason: {rejectionReason}",
            Type = NotificationType.BookingRejected,
            ReferenceUrl = $"/Booking/Details/{booking.BookingId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Booking rejected and farmer notified.";
        return RedirectToAction(nameof(BookingRequests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPickup(int id)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .FirstOrDefaultAsync(b => b.BookingId == id && b.OwnerId == owner.OwnerId);

        if (booking == null) return NotFound();

        if (booking.Status != BookingStatus.Confirmed)
        {
            TempData["ErrorMessage"] = "Only confirmed (paid) bookings can be picked up.";
            return RedirectToAction(nameof(BookingRequests));
        }

        booking.Status = BookingStatus.InUse;
        booking.PickupDate = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        // Update equipment status to InUse
        booking.Equipment.AvailabilityStatus = AvailabilityStatus.InUse;

        // Notification to farmer
        var notification = new Notification
        {
            UserId = booking.FarmerId,
            Title = "Equipment Picked Up",
            Message = $"You have picked up '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}). Happy farming!",
            Type = NotificationType.BookingConfirmed,
            ReferenceUrl = $"/Booking/Details/{booking.BookingId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Equipment marked as Picked Up / In Use.";
        return RedirectToAction(nameof(BookingRequests));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReturned(int id, string? conditionNotes, decimal additionalCharges, string? damageNotes)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .FirstOrDefaultAsync(b => b.BookingId == id && b.OwnerId == owner.OwnerId);

        if (booking == null) return NotFound();

        if (booking.Status != BookingStatus.InUse && booking.Status != BookingStatus.PickedUp)
        {
            TempData["ErrorMessage"] = "Only active rentals can be marked as returned.";
            return RedirectToAction(nameof(BookingRequests));
        }

        booking.Status = BookingStatus.Completed;
        booking.ReturnDate = DateTime.UtcNow;
        booking.EquipmentConditionOnReturn = conditionNotes ?? "Good condition";
        booking.AdditionalCharges = additionalCharges;
        booking.DamageNotes = damageNotes;
        booking.UpdatedAt = DateTime.UtcNow;

        // Restore equipment availability to Available
        booking.Equipment.AvailabilityStatus = AvailabilityStatus.Available;

        // Notification to farmer asking for review
        var notification = new Notification
        {
            UserId = booking.FarmerId,
            Title = "Rental Completed - Leave a Review!",
            Message = $"Your rental for '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}) is complete. Please submit a review to help the farming community!",
            Type = NotificationType.BookingCompleted,
            ReferenceUrl = $"/Booking/Details/{booking.BookingId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Equipment marked as returned. Booking completed successfully!";
        return RedirectToAction(nameof(BookingRequests));
    }

    [HttpGet]
    public async Task<IActionResult> Earnings()
    {
        await _bookingService.SyncBookingStatusesAsync();
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var bookings = await _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Where(b => b.OwnerId == owner.OwnerId)
            .ToListAsync();

        var completed = bookings.Where(b => b.Status == BookingStatus.Completed).ToList();
        var currentMonth = DateTime.UtcNow.Month;
        var currentYear = DateTime.UtcNow.Year;

        // Equipment breakdown
        var breakdown = completed
            .GroupBy(b => new { b.EquipmentId, b.Equipment.EquipmentName, b.Equipment.Category.CategoryName })
            .Select(g => new EquipmentEarningItem
            {
                EquipmentId = g.Key.EquipmentId,
                EquipmentName = g.Key.EquipmentName,
                CategoryName = g.Key.CategoryName,
                TotalRentals = g.Count(),
                TotalRentalDays = g.Sum(x => x.NumberOfDays),
                TotalRevenue = g.Sum(x => x.SubTotal + x.AdditionalCharges)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToList();

        // Generate last 6 months revenue for Chart.js
        var monthlyLabels = new List<string>();
        var monthlyRevenue = new List<decimal>();

        for (int i = 5; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddMonths(-i);
            var m = date.Month;
            var y = date.Year;
            var label = date.ToString("MMM yyyy");
            var rev = completed
                .Where(b => b.CreatedAt.Month == m && b.CreatedAt.Year == y)
                .Sum(b => b.SubTotal + b.AdditionalCharges);

            monthlyLabels.Add(label);
            monthlyRevenue.Add(rev);
        }

        var model = new EarningsViewModel
        {
            TotalEarnings = completed.Sum(b => b.SubTotal + b.AdditionalCharges),
            MonthlyEarnings = completed
                .Where(b => b.CreatedAt.Month == currentMonth && b.CreatedAt.Year == currentYear)
                .Sum(b => b.SubTotal + b.AdditionalCharges),
            TotalBookings = bookings.Count,
            CompletedRentals = completed.Count,
            PendingRentals = bookings.Count(b => b.Status == BookingStatus.Pending || b.Status == BookingStatus.PaymentPending),
            EquipmentBreakdown = breakdown,
            MonthlyLabels = monthlyLabels,
            MonthlyRevenueData = monthlyRevenue
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> VerifyPickup(string? code)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var model = new VerifyQRViewModel
        {
            BookingCode = code
        };

        if (string.IsNullOrWhiteSpace(code))
        {
            return View(model);
        }

        model.HasSearched = true;

        // Extract code if raw QR payload was scanned (e.g. AGRIRENT-VERIFY|Code:AGR-2026-000001|...)
        var searchCode = code.Trim();
        if (searchCode.Contains("Code:"))
        {
            var parts = searchCode.Split('|');
            foreach (var part in parts)
            {
                if (part.StartsWith("Code:"))
                {
                    searchCode = part.Substring(5).Trim();
                    break;
                }
            }
        }

        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Farmer)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.BookingCode == searchCode && b.OwnerId == owner.OwnerId);

        if (booking == null)
        {
            model.IsValid = false;
            model.Message = $"No matching booking found with code '{searchCode}' for your equipment fleet.";
            return View(model);
        }

        model.Booking = booking;

        if (booking.Status == BookingStatus.Confirmed)
        {
            model.IsValid = true;
            model.Message = "Valid Pickup Pass! Payment is confirmed and equipment is ready for dispatch.";
        }
        else if (booking.Status == BookingStatus.InUse || booking.Status == BookingStatus.PickedUp)
        {
            model.IsValid = false;
            model.Message = "Equipment has already been picked up and is currently In Use.";
        }
        else if (booking.Status == BookingStatus.Completed)
        {
            model.IsValid = false;
            model.Message = "This booking has already been marked as Completed.";
        }
        else
        {
            model.IsValid = false;
            model.Message = $"Booking is not ready for pickup (Current Status: {booking.Status}). Payment must be confirmed first.";
        }

        return View(model);
    }
}
