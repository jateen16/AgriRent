using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.ViewModels.Account;

namespace AgricultureEquipmentRental.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IWebHostEnvironment _hostEnvironment;
    private readonly ApplicationDbContext _context;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        RoleManager<IdentityRole> roleManager,
        IWebHostEnvironment hostEnvironment,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _hostEnvironment = hostEnvironment;
        _context = context;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToDashboard();
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Validate Role
        if (model.Role != "Farmer" && model.Role != "Owner" && model.Role != "Organization")
        {
            ModelState.AddModelError("Role", "Invalid role selected.");
            return View(model);
        }

        // Process Profile Image Upload if provided
        string? profileImagePath = null;
        if (model.ProfileImage != null && model.ProfileImage.Length > 0)
        {
            // Validate extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(model.ProfileImage.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ProfileImage", "Only .jpg, .jpeg, and .png images are allowed.");
                return View(model);
            }

            // Validate size (5MB max)
            if (model.ProfileImage.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("ProfileImage", "Profile photo size must be less than 5MB.");
                return View(model);
            }

            string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "profiles");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ProfileImage.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.ProfileImage.CopyToAsync(fileStream);
            }

            profileImagePath = "/uploads/profiles/" + uniqueFileName;
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            PhoneNumber = model.Phone,
            FullName = model.FullName,
            Address = model.Address,
            Village = model.Village,
            Taluka = model.Taluka,
            District = model.District,
            State = model.State,
            Pincode = model.Pincode,
            ProfileImagePath = profileImagePath,
            IsActive = true,
            // Admin needs to verify owners and organizations. Farmers are verified by default.
            IsVerified = model.Role == "Farmer",
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            // Assign Role
            await _userManager.AddToRoleAsync(user, model.Role);

            // If owner or organization, create their EquipmentOwner record
            if (model.Role == "Owner" || model.Role == "Organization")
            {
                var owner = new EquipmentOwner
                {
                    UserId = user.Id,
                    OwnerType = model.Role == "Organization" 
                        ? Models.Enums.OwnerType.Organization 
                        : Models.Enums.OwnerType.PrivateOwner,
                    Description = $"{user.FullName}'s Rental Profile",
                    VerificationStatus = Models.Enums.VerificationStatus.Pending,
                    // CHC has auto-approval by default, but starts as Pending registration verification by Admin
                    AutoApproveBookings = model.Role == "Organization", 
                    CreatedAt = DateTime.UtcNow
                };

                _context.EquipmentOwners.Add(owner);
                await _context.SaveChangesAsync();
            }

            // Sign In User
            await _signInManager.SignInAsync(user, isPersistent: false);
            
            // Create welcome notification
            var welcomeNotification = new Notification
            {
                UserId = user.Id,
                Title = "Welcome to AgriRent!",
                Message = $"Hi {user.FullName}, your registration as a {model.Role} was successful. Enjoy renting agricultural equipment!",
                Type = Models.Enums.NotificationType.Registration,
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(welcomeNotification);
            await _context.SaveChangesAsync();

            return RedirectToDashboard();
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToDashboard();
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "Your account has been deactivated. Please contact support.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToDashboard();
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            // Do not reveal that the user does not exist for security reasons
            TempData["SuccessMessage"] = "If your email is registered, you will receive password reset instructions.";
            return RedirectToAction("Login");
        }

        // Simulating email dispatch since SMTP is excluded
        TempData["SuccessMessage"] = "In a real system, a password reset link would be sent. For this demo project, you can ask your DB admin or seed a new password.";
        return RedirectToAction("Login");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.Count > 0 ? roles[0] : "Farmer";

        var model = new ProfileViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email!,
            Phone = user.PhoneNumber ?? string.Empty,
            Address = user.Address,
            Village = user.Village,
            Taluka = user.Taluka,
            District = user.District,
            State = user.State,
            Pincode = user.Pincode,
            ProfileImagePath = user.ProfileImagePath,
            IsVerified = user.IsVerified,
            IsActive = user.IsActive,
            Role = role
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null)
        {
            return NotFound("User not found.");
        }

        // Verify the logged-in user is only editing their own profile (or admin)
        var currentUserId = _userManager.GetUserId(User);
        if (currentUserId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        // Process profile image upload
        if (model.ProfileImage != null && model.ProfileImage.Length > 0)
        {
            // Validate extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(model.ProfileImage.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ProfileImage", "Only .jpg, .jpeg, and .png images are allowed.");
                return View(model);
            }

            // Validate size (5MB max)
            if (model.ProfileImage.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError("ProfileImage", "Profile photo size must be less than 5MB.");
                return View(model);
            }

            string uploadsFolder = Path.Combine(_hostEnvironment.WebRootPath, "uploads", "profiles");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Remove old profile image file if exists
            if (!string.IsNullOrEmpty(user.ProfileImagePath))
            {
                string oldPath = Path.Combine(_hostEnvironment.WebRootPath, user.ProfileImagePath.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                {
                    try { System.IO.File.Delete(oldPath); } catch {}
                }
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.ProfileImage.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await model.ProfileImage.CopyToAsync(fileStream);
            }

            user.ProfileImagePath = "/uploads/profiles/" + uniqueFileName;
        }

        user.FullName = model.FullName;
        user.PhoneNumber = model.Phone;
        user.Address = model.Address;
        user.Village = model.Village;
        user.Taluka = model.Taluka;
        user.District = model.District;
        user.State = model.State;
        user.Pincode = model.Pincode;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Profile));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private IActionResult RedirectToDashboard()
    {
        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Dashboard", "Admin");
        }
        else if (User.IsInRole("Farmer"))
        {
            return RedirectToAction("Dashboard", "Farmer");
        }
        else if (User.IsInRole("Owner"))
        {
            return RedirectToAction("Dashboard", "Owner");
        }
        else if (User.IsInRole("Organization"))
        {
            return RedirectToAction("Dashboard", "Organization");
        }
        return RedirectToAction("Index", "Home");
    }
}
