using System;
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
using AgricultureEquipmentRental.ViewModels.Booking;

namespace AgricultureEquipmentRental.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBookingService _bookingService;
    private readonly IEquipmentService _equipmentService;

    public BookingController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IBookingService bookingService,
        IEquipmentService equipmentService)
    {
        _context = context;
        _userManager = userManager;
        _bookingService = bookingService;
        _equipmentService = equipmentService;
    }

    [HttpGet]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<IActionResult> Create(int equipmentId)
    {
        var equipment = await _equipmentService.GetByIdAsync(equipmentId);
        if (equipment == null) return NotFound();

        if (equipment.VerificationStatus != VerificationStatus.Approved || equipment.AvailabilityStatus == AvailabilityStatus.Maintenance || equipment.AvailabilityStatus == AvailabilityStatus.Inactive)
        {
            TempData["ErrorMessage"] = "This equipment is currently unavailable for booking.";
            return RedirectToAction("Details", "Equipment", new { id = equipmentId });
        }

        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser != null && equipment.Owner.UserId == currentUser.Id)
        {
            TempData["ErrorMessage"] = "You cannot rent your own machinery.";
            return RedirectToAction("Details", "Equipment", new { id = equipmentId });
        }

        var startDate = DateTime.UtcNow.Date.AddDays(1);
        var endDate = DateTime.UtcNow.Date.AddDays(2);
        var days = (int)(endDate - startDate).TotalDays + 1;
        var subTotal = days * equipment.DailyRate;
        var estimatedDistance = _bookingService.EstimateDistance(currentUser, equipment);
        var travelCost = _bookingService.CalculateTravelCost(estimatedDistance);
        var totalAmount = subTotal + travelCost + equipment.SecurityDeposit;

        var model = new BookingCreateViewModel
        {
            EquipmentId = equipmentId,
            Equipment = equipment,
            StartDate = startDate,
            EndDate = endDate,
            NumberOfDays = days,
            DailyRate = equipment.DailyRate,
            SecurityDeposit = equipment.SecurityDeposit,
            DistanceKm = estimatedDistance,
            TravelRatePerKm = 20.00m,
            TravelCost = travelCost,
            SubTotal = subTotal,
            TotalAmount = totalAmount
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Farmer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel viewModel)
    {
        var equipment = await _equipmentService.GetByIdAsync(viewModel.EquipmentId);
        if (equipment == null) return NotFound();

        viewModel.Equipment = equipment;

        // Date validation rules
        if (viewModel.StartDate.Date < DateTime.UtcNow.Date)
        {
            ModelState.AddModelError("StartDate", "Start date cannot be in the past.");
        }
        if (viewModel.EndDate.Date < viewModel.StartDate.Date)
        {
            ModelState.AddModelError("EndDate", "Return date cannot be earlier than start date.");
        }

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        // Server-side real-time availability check
        bool isAvailable = await _bookingService.CheckAvailabilityAsync(viewModel.EquipmentId, viewModel.StartDate, viewModel.EndDate);
        if (!isAvailable)
        {
            ModelState.AddModelError(string.Empty, "Sorry, this equipment has already been booked for the selected date range. Please choose different dates.");
            return View(viewModel);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var booking = new Booking
        {
            EquipmentId = viewModel.EquipmentId,
            FarmerId = user.Id,
            StartDate = viewModel.StartDate.Date,
            EndDate = viewModel.EndDate.Date,
            DistanceKm = Math.Max(0, viewModel.DistanceKm)
        };

        var createdBooking = await _bookingService.CreateBookingAsync(booking);
        if (createdBooking == null)
        {
            ModelState.AddModelError(string.Empty, "An error occurred while creating your booking. Please try again.");
            return View(viewModel);
        }

        // If auto-approved (CHC), redirect straight to checkout, otherwise redirect to details
        if (createdBooking.Status == BookingStatus.PaymentPending)
        {
            TempData["SuccessMessage"] = "Booking automatically approved by Government CHC! Proceed to complete payment.";
            return RedirectToAction("Checkout", "Payment", new { bookingId = createdBooking.BookingId });
        }

        TempData["SuccessMessage"] = "Booking request submitted successfully! Awaiting owner approval.";
        return RedirectToAction(nameof(Details), new { id = createdBooking.BookingId });
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> CheckAvailability(int equipmentId, DateTime startDate, DateTime endDate, double distanceKm = 10)
    {
        var equipment = await _equipmentService.GetByIdAsync(equipmentId);
        if (equipment == null)
        {
            return Json(new { available = false, message = "Equipment not found." });
        }

        if (startDate.Date < DateTime.UtcNow.Date || endDate.Date < startDate.Date)
        {
            return Json(new { available = false, message = "Invalid date range selected." });
        }

        bool available = await _bookingService.CheckAvailabilityAsync(equipmentId, startDate, endDate);
        var days = (int)(endDate.Date - startDate.Date).TotalDays + 1;
        if (days < 1) days = 1;

        if (distanceKm < 0) distanceKm = 0;
        var travelCost = _bookingService.CalculateTravelCost(distanceKm);
        var subTotal = days * equipment.DailyRate;
        var total = subTotal + travelCost + equipment.SecurityDeposit;

        return Json(new
        {
            available = available,
            numberOfDays = days,
            dailyRate = equipment.DailyRate,
            subTotal = subTotal,
            distanceKm = distanceKm,
            travelRatePerKm = 20.00m,
            travelCost = travelCost,
            securityDeposit = equipment.SecurityDeposit,
            totalAmount = total,
            message = available ? "Equipment is available for these dates!" : "Equipment is already booked for these dates."
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        bool isFarmer = booking.FarmerId == user.Id;
        bool isOwner = booking.Owner.UserId == user.Id;
        bool isAdmin = User.IsInRole("Admin");

        if (!isFarmer && !isOwner && !isAdmin)
        {
            return Forbid();
        }

        bool canCancel = isFarmer && (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.PaymentPending);
        bool canPay = isFarmer && (booking.Status == BookingStatus.PaymentPending || booking.Status == BookingStatus.Approved);
        bool canReview = isFarmer && booking.Status == BookingStatus.Completed && booking.Review == null;

        var model = new BookingDetailsViewModel
        {
            Booking = booking,
            IsFarmer = isFarmer,
            IsOwner = isOwner,
            IsAdmin = isAdmin,
            CanCancel = canCancel,
            CanPay = canPay,
            CanReview = canReview
        };

        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<IActionResult> MyBookings(string? status)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var bookings = (await _bookingService.GetByFarmerAsync(user.Id)).ToList();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, out var bookingStatus))
        {
            bookings = bookings.Where(b => b.Status == bookingStatus).ToList();
        }

        ViewBag.CurrentStatus = status;
        return View(bookings);
    }

    [HttpPost]
    [Authorize(Roles = "Farmer,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? cancellationReason)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var result = await _bookingService.CancelBookingAsync(id, user.Id, cancellationReason);
        if (result)
        {
            TempData["SuccessMessage"] = "Booking cancelled successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Unable to cancel booking in its current status.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
