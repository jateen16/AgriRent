using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Services;

public class EquipmentService : IEquipmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileService _fileService;

    public EquipmentService(ApplicationDbContext context, IFileService fileService)
    {
        _context = context;
        _fileService = fileService;
    }

    public async Task<Equipment?> GetByIdAsync(int id)
    {
        return await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .Include(e => e.Reviews)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(e => e.EquipmentId == id);
    }

    public async Task<IEnumerable<Equipment>> GetAllAsync()
    {
        return await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Equipment>> GetByOwnerAsync(int ownerId)
    {
        return await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Where(e => e.OwnerId == ownerId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Equipment>> GetPendingVerificationAsync()
    {
        return await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .Where(e => e.VerificationStatus == VerificationStatus.Pending)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Equipment>> GetFeaturedAsync(int count)
    {
        return await _context.Equipment
            .AsNoTracking()
            .Include(e => e.Category)
            .Include(e => e.Images)
            .Include(e => e.Reviews)
            .Where(e => e.VerificationStatus == VerificationStatus.Approved && e.AvailabilityStatus == AvailabilityStatus.Available)
            .OrderByDescending(e => e.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<bool> CreateAsync(Equipment equipment, List<IFormFile> images)
    {
        equipment.CreatedAt = DateTime.UtcNow;
        equipment.UpdatedAt = DateTime.UtcNow;
        equipment.VerificationStatus = VerificationStatus.Pending; // Requires admin verification
        equipment.AvailabilityStatus = AvailabilityStatus.Available;

        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync(); // Save first to get EquipmentId

        if (images != null && images.Count > 0)
        {
            for (int i = 0; i < images.Count; i++)
            {
                var file = images[i];
                if (file.Length > 0)
                {
                    string imagePath = await _fileService.SaveFileAsync(file, "equipment");
                    var equipmentImage = new EquipmentImage
                    {
                        EquipmentId = equipment.EquipmentId,
                        ImagePath = imagePath,
                        IsPrimary = (i == 0), // Make first image primary
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.EquipmentImages.Add(equipmentImage);
                }
            }
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> UpdateAsync(Equipment equipment, List<IFormFile>? newImages, List<int>? deleteImageIds)
    {
        var existing = await _context.Equipment
            .Include(e => e.Images)
            .FirstOrDefaultAsync(e => e.EquipmentId == equipment.EquipmentId);

        if (existing == null) return false;

        // Map updated fields
        existing.EquipmentName = equipment.EquipmentName;
        existing.Brand = equipment.Brand;
        existing.Model = equipment.Model;
        existing.ManufacturingYear = equipment.ManufacturingYear;
        existing.Description = equipment.Description;
        existing.DailyRate = equipment.DailyRate;
        existing.WeeklyRate = equipment.WeeklyRate;
        existing.SecurityDeposit = equipment.SecurityDeposit;
        existing.CategoryId = equipment.CategoryId;
        existing.Location = equipment.Location;
        existing.Village = equipment.Village;
        existing.Taluka = equipment.Taluka;
        existing.District = equipment.District;
        existing.State = equipment.State;
        existing.Pincode = equipment.Pincode;
        existing.AvailabilityStatus = equipment.AvailabilityStatus;
        existing.UpdatedAt = DateTime.UtcNow;

        // If updated by owner, reset verification to pending
        existing.VerificationStatus = VerificationStatus.Pending;

        // 1. Delete requested images
        if (deleteImageIds != null && deleteImageIds.Count > 0)
        {
            var imagesToDelete = existing.Images.Where(img => deleteImageIds.Contains(img.ImageId)).ToList();
            foreach (var img in imagesToDelete)
            {
                _fileService.DeleteFile(img.ImagePath);
                _context.EquipmentImages.Remove(img);
            }
        }

        // 2. Upload new images
        if (newImages != null && newImages.Count > 0)
        {
            // Determine if there are already active primary images
            bool hasPrimary = existing.Images.Any(img => img.IsPrimary && !(deleteImageIds?.Contains(img.ImageId) ?? false));

            for (int i = 0; i < newImages.Count; i++)
            {
                var file = newImages[i];
                if (file.Length > 0)
                {
                    string imagePath = await _fileService.SaveFileAsync(file, "equipment");
                    var equipmentImage = new EquipmentImage
                    {
                        EquipmentId = existing.EquipmentId,
                        ImagePath = imagePath,
                        IsPrimary = !hasPrimary && (i == 0), // If no primary exists, make the first new one primary
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.EquipmentImages.Add(equipmentImage);
                    if (!hasPrimary && (i == 0)) hasPrimary = true;
                }
            }
        }

        await _context.SaveChangesAsync();

        // 3. Post-save safety check: Ensure at least one image is primary if any images exist
        var updatedImages = await _context.EquipmentImages.Where(img => img.EquipmentId == existing.EquipmentId).ToListAsync();
        if (updatedImages.Count > 0 && !updatedImages.Any(img => img.IsPrimary))
        {
            updatedImages[0].IsPrimary = true;
            await _context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var equipment = await _context.Equipment
            .Include(e => e.Images)
            .FirstOrDefaultAsync(e => e.EquipmentId == id);

        if (equipment == null) return false;

        // Delete associated image files
        foreach (var img in equipment.Images)
        {
            _fileService.DeleteFile(img.ImagePath);
        }

        _context.Equipment.Remove(equipment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> VerifyEquipmentAsync(int id, VerificationStatus status, string? rejectionReason)
    {
        var equipment = await _context.Equipment
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(e => e.EquipmentId == id);

        if (equipment == null) return false;

        equipment.VerificationStatus = status;
        equipment.UpdatedAt = DateTime.UtcNow;

        // Create notification for owner
        var title = status == VerificationStatus.Approved ? "Equipment Approved!" : "Equipment Rejected";
        var message = status == VerificationStatus.Approved
            ? $"Your equipment '{equipment.EquipmentName}' has been verified and approved. It is now publicly listable."
            : $"Your equipment '{equipment.EquipmentName}' was rejected. Reason: {rejectionReason ?? "No reason specified."}";

        var notification = new Notification
        {
            UserId = equipment.Owner.UserId,
            Title = title,
            Message = message,
            Type = status == VerificationStatus.Approved 
                ? NotificationType.EquipmentApproved 
                : NotificationType.EquipmentRejected,
            ReferenceUrl = $"/Equipment/Details/{equipment.EquipmentId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAvailabilityAsync(int id, AvailabilityStatus status)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment == null) return false;

        equipment.AvailabilityStatus = status;
        equipment.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}
