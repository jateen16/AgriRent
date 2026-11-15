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
using AgricultureEquipmentRental.ViewModels.Admin;

namespace AgricultureEquipmentRental.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IUserService _userService;
    private readonly IEquipmentService _equipmentService;
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        ApplicationDbContext context,
        IUserService userService,
        IEquipmentService equipmentService,
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userService = userService;
        _equipmentService = equipmentService;
        _bookingService = bookingService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        await _bookingService.SyncBookingStatusesAsync();
        var farmers = await _userManager.GetUsersInRoleAsync("Farmer");
        var owners = await _userManager.GetUsersInRoleAsync("Owner");
        var orgs = await _userManager.GetUsersInRoleAsync("Organization");

        var model = new AdminDashboardViewModel
        {
            TotalFarmers = farmers.Count,
            TotalOwners = owners.Count,
            TotalOrganizations = orgs.Count,
            TotalEquipment = await _context.Equipment.CountAsync(),
            PendingEquipmentApprovals = await _context.Equipment.CountAsync(e => e.VerificationStatus == VerificationStatus.Pending),
            TotalBookings = await _context.Bookings.CountAsync(),
            ActiveRentals = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.InUse || b.Status == BookingStatus.PickedUp),
            CompletedRentals = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Completed),
            TotalRevenue = await _context.Payments.Where(p => p.PaymentStatus == PaymentStatus.Successful).SumAsync(p => p.Amount),
            PendingReviewsCount = await _context.Reviews.CountAsync(r => !r.IsApproved),

            RecentUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(5)
                .ToListAsync(),

            RecentEquipment = await _context.Equipment
                .Include(e => e.Category)
                .Include(e => e.Owner)
                    .ThenInclude(o => o.User)
                .OrderByDescending(e => e.CreatedAt)
                .Take(5)
                .ToListAsync(),

            RecentBookings = await _context.Bookings
                .Include(b => b.Equipment)
                .Include(b => b.Farmer)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Users(string? selectedRole, string? searchQuery)
    {
        var usersQuery = _context.Users.Include(u => u.OwnerProfile).AsQueryable();

        if (!string.IsNullOrEmpty(searchQuery))
        {
            usersQuery = usersQuery.Where(u => u.FullName.Contains(searchQuery) || u.Email!.Contains(searchQuery) || u.PhoneNumber!.Contains(searchQuery));
        }

        var allUsers = await usersQuery.ToListAsync();
        var filteredUsers = allUsers.ToList();

        if (!string.IsNullOrEmpty(selectedRole))
        {
            filteredUsers.Clear();
            foreach (var user in allUsers)
            {
                if (await _userManager.IsInRoleAsync(user, selectedRole))
                {
                    filteredUsers.Add(user);
                }
            }
        }

        var model = new UserManagementViewModel
        {
            SelectedRole = selectedRole,
            SearchQuery = searchQuery,
            Users = filteredUsers.OrderByDescending(u => u.CreatedAt).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> UserDetails(string id)
    {
        var user = await _userService.GetByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);
        ViewBag.RoleName = roles.FirstOrDefault() ?? "Farmer";

        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserActive(string id)
    {
        var result = await _userService.ToggleActiveAsync(id);
        if (!result)
        {
            TempData["ErrorMessage"] = "Failed to update user active status.";
        }
        else
        {
            TempData["SuccessMessage"] = "User status updated successfully.";
        }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyUser(string id, bool isVerified)
    {
        var result = await _userService.VerifyUserAsync(id, isVerified);
        if (!result)
        {
            TempData["ErrorMessage"] = "Failed to verify user profile.";
        }
        else
        {
            TempData["SuccessMessage"] = isVerified 
                ? "User profile verified successfully." 
                : "User profile verification reset.";
        }
        return RedirectToAction(nameof(UserDetails), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAutoApprove(int ownerId)
    {
        var owner = await _context.EquipmentOwners.FindAsync(ownerId);
        if (owner == null)
        {
            return NotFound("Owner profile not found.");
        }

        owner.AutoApproveBookings = !owner.AutoApproveBookings;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Auto-approve booking settings updated to: {owner.AutoApproveBookings}";
        return RedirectToAction(nameof(UserDetails), new { id = owner.UserId });
    }

    [HttpGet]
    public async Task<IActionResult> EquipmentApprovals()
    {
        var pending = await _equipmentService.GetPendingVerificationAsync();
        var model = new EquipmentApprovalViewModel
        {
            PendingEquipment = pending.ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveEquipment(int id)
    {
        var result = await _equipmentService.VerifyEquipmentAsync(id, VerificationStatus.Approved, null);
        if (result)
        {
            TempData["SuccessMessage"] = "Equipment approved successfully.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to approve equipment.";
        }
        return RedirectToAction(nameof(EquipmentApprovals));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectEquipment(int id, string rejectionReason)
    {
        if (string.IsNullOrEmpty(rejectionReason))
        {
            TempData["ErrorMessage"] = "Rejection reason is required.";
            return RedirectToAction(nameof(EquipmentApprovals));
        }

        var result = await _equipmentService.VerifyEquipmentAsync(id, VerificationStatus.Rejected, rejectionReason);
        if (result)
        {
            TempData["SuccessMessage"] = "Equipment rejected and owner notified.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to reject equipment.";
        }
        return RedirectToAction(nameof(EquipmentApprovals));
    }

    [HttpGet]
    public async Task<IActionResult> Bookings()
    {
        await _bookingService.SyncBookingStatusesAsync();
        var bookings = await _context.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Farmer)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        
        return View(bookings);
    }

    [HttpGet]
    public async Task<IActionResult> Reviews()
    {
        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Equipment)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        
        return View(reviews);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Review removed successfully.";
        return RedirectToAction(nameof(Reviews));
    }
}
