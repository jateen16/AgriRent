using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Interfaces;

public interface IEquipmentService
{
    Task<Equipment?> GetByIdAsync(int id);
    Task<IEnumerable<Equipment>> GetAllAsync();
    Task<IEnumerable<Equipment>> GetByOwnerAsync(int ownerId);
    Task<IEnumerable<Equipment>> GetPendingVerificationAsync();
    Task<IEnumerable<Equipment>> GetFeaturedAsync(int count);
    Task<bool> CreateAsync(Equipment equipment, List<IFormFile> images);
    Task<bool> UpdateAsync(Equipment equipment, List<IFormFile>? newImages, List<int>? deleteImageIds);
    Task<bool> DeleteAsync(int id);
    Task<bool> VerifyEquipmentAsync(int id, VerificationStatus status, string? rejectionReason);
    Task<bool> UpdateAvailabilityAsync(int id, AvailabilityStatus status);
}
