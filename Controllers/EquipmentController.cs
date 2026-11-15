using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;
using AgricultureEquipmentRental.ViewModels.Equipment;

namespace AgricultureEquipmentRental.Controllers;

public class EquipmentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEquipmentService _equipmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public EquipmentController(
        ApplicationDbContext context,
        IEquipmentService equipmentService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _equipmentService = equipmentService;
        _userManager = userManager;
    }

    private async Task<EquipmentOwner?> GetCurrentOwnerAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return null;

        return await _context.EquipmentOwners.FirstOrDefaultAsync(o => o.UserId == user.Id);
    }

    private async Task<List<SelectListItem>> GetCategorySelectListAsync()
    {
        return await _context.EquipmentCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            })
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Index(EquipmentSearchViewModel model)
    {
        // Public marketplace: Only show verified (approved) equipment that is not Inactive
        var query = _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .Include(e => e.Reviews)
            .Where(e => e.VerificationStatus == VerificationStatus.Approved && e.AvailabilityStatus != AvailabilityStatus.Inactive)
            .AsQueryable();

        // 1. Category Filter
        if (model.CategoryId.HasValue && model.CategoryId > 0)
        {
            query = query.Where(e => e.CategoryId == model.CategoryId.Value);
        }

        // 2. Location Search (matches district, taluka, village, or address)
        if (!string.IsNullOrWhiteSpace(model.Location))
        {
            var loc = model.Location.Trim().ToLower();
            query = query.Where(e => e.District.ToLower().Contains(loc) ||
                                     e.Taluka.ToLower().Contains(loc) ||
                                     e.Village.ToLower().Contains(loc) ||
                                     e.Location.ToLower().Contains(loc) ||
                                     e.Pincode.Contains(loc));
        }

        // 3. Price Filter
        if (model.MinPrice.HasValue)
        {
            query = query.Where(e => e.DailyRate >= model.MinPrice.Value);
        }
        if (model.MaxPrice.HasValue)
        {
            query = query.Where(e => e.DailyRate <= model.MaxPrice.Value);
        }

        // 4. Owner Type Filter
        if (model.OwnerType.HasValue)
        {
            query = query.Where(e => e.Owner.OwnerType == model.OwnerType.Value);
        }

        // 5. Date Overlap Availability Filter (if dates provided)
        if (model.StartDate.HasValue && model.EndDate.HasValue && model.StartDate.Value <= model.EndDate.Value)
        {
            var start = model.StartDate.Value;
            var end = model.EndDate.Value;
            var blockingStatuses = new[] {
                BookingStatus.Pending, BookingStatus.Approved, BookingStatus.PaymentPending,
                BookingStatus.Confirmed, BookingStatus.PickedUp, BookingStatus.InUse
            };

            // Exclude equipment with active overlapping bookings
            var overlappingEquipmentIds = await _context.Bookings
                .Where(b => blockingStatuses.Contains(b.Status) && b.StartDate < end && b.EndDate > start)
                .Select(b => b.EquipmentId)
                .Distinct()
                .ToListAsync();

            query = query.Where(e => !overlappingEquipmentIds.Contains(e.EquipmentId) && e.AvailabilityStatus != AvailabilityStatus.Maintenance);
        }

        // 6. Sorting
        query = model.SortBy switch
        {
            "PriceAsc" => query.OrderBy(e => e.DailyRate),
            "PriceDesc" => query.OrderByDescending(e => e.DailyRate),
            "Rating" => query.OrderByDescending(e => e.Reviews.Any() ? e.Reviews.Average(r => r.Rating) : 0),
            _ => query.OrderByDescending(e => e.CreatedAt)
        };

        model.EquipmentList = await query.ToListAsync();
        model.Categories = await GetCategorySelectListAsync();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null) return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);
        bool isOwner = currentUser != null && equipment.Owner.UserId == currentUser.Id;

        double avgRating = equipment.Reviews.Any(r => r.IsApproved) 
            ? equipment.Reviews.Where(r => r.IsApproved).Average(r => r.Rating) 
            : 0;

        var model = new EquipmentDetailsViewModel
        {
            Equipment = equipment,
            AverageRating = Math.Round(avgRating, 1),
            ReviewsCount = equipment.Reviews.Count(r => r.IsApproved),
            IsOwner = isOwner
        };

        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = "Owner,Organization")]
    public async Task<IActionResult> Create()
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var model = new EquipmentCreateViewModel
        {
            Categories = await GetCategorySelectListAsync(),
            Village = owner.User.Village,
            Taluka = owner.User.Taluka,
            District = owner.User.District,
            State = owner.User.State,
            Pincode = owner.User.Pincode,
            Location = owner.User.Address
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Organization")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentCreateViewModel viewModel)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        if (!ModelState.IsValid)
        {
            viewModel.Categories = await GetCategorySelectListAsync();
            return View(viewModel);
        }

        var equipment = new Models.Equipment
        {
            OwnerId = owner.OwnerId,
            CategoryId = viewModel.CategoryId,
            EquipmentName = viewModel.EquipmentName,
            Brand = viewModel.Brand,
            Model = viewModel.Model,
            ManufacturingYear = viewModel.ManufacturingYear,
            Description = viewModel.Description,
            DailyRate = viewModel.DailyRate,
            WeeklyRate = viewModel.WeeklyRate,
            SecurityDeposit = viewModel.SecurityDeposit,
            Location = viewModel.Location,
            Village = viewModel.Village,
            Taluka = viewModel.Taluka,
            District = viewModel.District,
            State = viewModel.State,
            Pincode = viewModel.Pincode
        };

        var result = await _equipmentService.CreateAsync(equipment, viewModel.Images);
        if (result)
        {
            TempData["SuccessMessage"] = "Equipment registered successfully. It is now pending admin approval.";
            return RedirectToAction(nameof(MyEquipment));
        }

        ModelState.AddModelError(string.Empty, "Failed to save equipment.");
        viewModel.Categories = await GetCategorySelectListAsync();
        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Roles = "Owner,Organization")]
    public async Task<IActionResult> Edit(int id)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null || equipment.OwnerId != owner.OwnerId) return NotFound();

        var model = new EquipmentEditViewModel
        {
            EquipmentId = equipment.EquipmentId,
            CategoryId = equipment.CategoryId,
            Categories = await GetCategorySelectListAsync(),
            EquipmentName = equipment.EquipmentName,
            Brand = equipment.Brand,
            Model = equipment.Model,
            ManufacturingYear = equipment.ManufacturingYear,
            Description = equipment.Description,
            DailyRate = equipment.DailyRate,
            WeeklyRate = equipment.WeeklyRate,
            SecurityDeposit = equipment.SecurityDeposit,
            Location = equipment.Location,
            Village = equipment.Village,
            Taluka = equipment.Taluka,
            District = equipment.District,
            State = equipment.State,
            Pincode = equipment.Pincode,
            AvailabilityStatus = equipment.AvailabilityStatus,
            ExistingImages = equipment.Images.ToList()
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Organization")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EquipmentEditViewModel viewModel)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        if (!ModelState.IsValid)
        {
            viewModel.Categories = await GetCategorySelectListAsync();
            var eq = await _equipmentService.GetByIdAsync(viewModel.EquipmentId);
            viewModel.ExistingImages = eq?.Images.ToList() ?? new();
            return View(viewModel);
        }

        var equipment = new Models.Equipment
        {
            EquipmentId = viewModel.EquipmentId,
            OwnerId = owner.OwnerId,
            CategoryId = viewModel.CategoryId,
            EquipmentName = viewModel.EquipmentName,
            Brand = viewModel.Brand,
            Model = viewModel.Model,
            ManufacturingYear = viewModel.ManufacturingYear,
            Description = viewModel.Description,
            DailyRate = viewModel.DailyRate,
            WeeklyRate = viewModel.WeeklyRate,
            SecurityDeposit = viewModel.SecurityDeposit,
            Location = viewModel.Location,
            Village = viewModel.Village,
            Taluka = viewModel.Taluka,
            District = viewModel.District,
            State = viewModel.State,
            Pincode = viewModel.Pincode,
            AvailabilityStatus = viewModel.AvailabilityStatus
        };

        var result = await _equipmentService.UpdateAsync(equipment, viewModel.NewImages, viewModel.DeleteImageIds);
        if (result)
        {
            TempData["SuccessMessage"] = "Equipment details updated. Resubmitted for verification.";
            return RedirectToAction(nameof(MyEquipment));
        }

        ModelState.AddModelError(string.Empty, "Failed to update equipment.");
        viewModel.Categories = await GetCategorySelectListAsync();
        return View(viewModel);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Organization")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null || equipment.OwnerId != owner.OwnerId) return NotFound();

        // Check for active bookings
        bool hasActiveBookings = await _context.Bookings.AnyAsync(b => b.EquipmentId == id && 
            (b.Status == BookingStatus.InUse || b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Pending));

        if (hasActiveBookings)
        {
            TempData["ErrorMessage"] = "Cannot delete equipment with pending or active bookings.";
            return RedirectToAction(nameof(MyEquipment));
        }

        await _equipmentService.DeleteAsync(id);
        TempData["SuccessMessage"] = "Equipment deleted successfully.";
        return RedirectToAction(nameof(MyEquipment));
    }

    [HttpGet]
    [Authorize(Roles = "Owner,Organization")]
    public async Task<IActionResult> MyEquipment()
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var equipmentList = await _equipmentService.GetByOwnerAsync(owner.OwnerId);
        return View(equipmentList);
    }

    [HttpPost]
    [Authorize(Roles = "Owner,Organization")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMaintenance(int id)
    {
        var owner = await GetCurrentOwnerAsync();
        if (owner == null) return Challenge();

        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null || equipment.OwnerId != owner.OwnerId) return NotFound();

        var newStatus = equipment.AvailabilityStatus == AvailabilityStatus.Maintenance
            ? AvailabilityStatus.Available
            : AvailabilityStatus.Maintenance;

        await _equipmentService.UpdateAvailabilityAsync(id, newStatus);
        TempData["SuccessMessage"] = $"Equipment availability updated to: {newStatus}";
        return RedirectToAction(nameof(MyEquipment));
    }
}
