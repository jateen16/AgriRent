using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UserService(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<ApplicationUser?> GetByIdAsync(string id)
    {
        return await _context.Users
            .Include(u => u.OwnerProfile)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.OwnerProfile)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ApplicationUser>> GetByRoleAsync(string roleName)
    {
        var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
        var userIds = usersInRole.Select(u => u.Id).ToList();

        return await _context.Users
            .Include(u => u.OwnerProfile)
            .Where(u => userIds.Contains(u.Id))
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ToggleActiveAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<bool> VerifyUserAsync(string id, bool isVerified)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return false;

        user.IsVerified = isVerified;
        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            var ownerProfile = await _context.EquipmentOwners.FirstOrDefaultAsync(eo => eo.UserId == id);
            if (ownerProfile != null)
            {
                ownerProfile.VerificationStatus = isVerified 
                    ? Models.Enums.VerificationStatus.Approved 
                    : Models.Enums.VerificationStatus.Rejected;
                
                // Set default auto approve based on owner type (true for CHC, false for others)
                ownerProfile.AutoApproveBookings = ownerProfile.OwnerType == Models.Enums.OwnerType.GovernmentCHC;
            }

            // Create notification
            var notification = new Notification
            {
                UserId = user.Id,
                Title = isVerified ? "Account Verified!" : "Verification Update",
                Message = isVerified 
                    ? "Congratulations! Your account has been verified by the Administrator. You can now use all features."
                    : "Your verification request has been rejected or reset. Please contact support for details.",
                Type = isVerified 
                    ? Models.Enums.NotificationType.EquipmentApproved // Reuse approved notification
                    : Models.Enums.NotificationType.EquipmentRejected,
                CreatedAt = System.DateTime.UtcNow
            };
            _context.Notifications.Add(notification);

            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }
}
