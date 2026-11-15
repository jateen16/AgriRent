using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;
using AgricultureEquipmentRental.ViewModels.Home;

namespace AgricultureEquipmentRental.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEquipmentService _equipmentService;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(
        ApplicationDbContext context,
        IEquipmentService equipmentService,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _equipmentService = equipmentService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var farmerRole = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.NormalizedName == "FARMER");
        var totalFarmers = farmerRole != null
            ? await _context.UserRoles.CountAsync(ur => ur.RoleId == farmerRole.Id)
            : 0;

        var categories = await _context.EquipmentCategories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .ToListAsync();

        var featured = (await _equipmentService.GetFeaturedAsync(6)).ToList();

        var testimonials = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Equipment)
            .Where(r => r.IsApproved && r.Rating >= 4)
            .OrderByDescending(r => r.CreatedAt)
            .Take(3)
            .ToListAsync();

        var totalDistricts = await _context.Equipment
            .AsNoTracking()
            .Select(e => e.District)
            .Distinct()
            .CountAsync();

        var totalChc = await _context.EquipmentOwners
            .AsNoTracking()
            .CountAsync(o => o.OwnerType == OwnerType.GovernmentCHC);

        var totalEquipment = await _context.Equipment
            .AsNoTracking()
            .CountAsync(e => e.VerificationStatus == VerificationStatus.Approved);

        var viewModel = new HomeIndexViewModel
        {
            TotalEquipmentCount = totalEquipment,
            TotalFarmersCount = totalFarmers,
            TotalChcCount = totalChc,
            TotalDistrictsCount = Math.Max(totalDistricts, 1),
            Categories = categories,
            FeaturedEquipment = featured,
            RecentTestimonials = testimonials
        };

        return View(viewModel);
    }

    [HttpPost]
    public IActionResult SetLanguage(string culture, string returnUrl)
    {
        if (!string.IsNullOrEmpty(culture))
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    Path = "/",
                    SameSite = SameSiteMode.Lax
                }
            );
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
