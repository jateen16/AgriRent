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
using AgricultureEquipmentRental.ViewModels.Farmer;

namespace AgricultureEquipmentRental.Controllers;

[Authorize(Roles = "Farmer")]
public class FarmerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBookingService _bookingService;
    private readonly IEquipmentService _equipmentService;

    public FarmerController(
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
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var bookings = (await _bookingService.GetByFarmerAsync(user.Id)).ToList();
        var completed = bookings.Where(b => b.Status == BookingStatus.Completed).ToList();
        var recommended = (await _equipmentService.GetFeaturedAsync(4)).ToList();

        var model = new FarmerDashboardViewModel
        {
            Farmer = user,
            ActiveBookingsCount = bookings.Count(b => b.Status == BookingStatus.InUse || b.Status == BookingStatus.PickedUp || b.Status == BookingStatus.Confirmed),
            PendingBookingsCount = bookings.Count(b => b.Status == BookingStatus.Pending || b.Status == BookingStatus.PaymentPending),
            CompletedRentalsCount = completed.Count,
            TotalSpent = completed.Sum(b => b.TotalAmount + b.AdditionalCharges),
            RecentBookings = bookings.Take(5).ToList(),
            RecommendedEquipment = recommended
        };

        return View(model);
    }
}
