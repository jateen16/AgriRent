using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Interfaces;

public interface IBookingService
{
    Task<bool> CheckAvailabilityAsync(int equipmentId, DateTime startDate, DateTime endDate, int? excludeBookingId = null);
    Task<Booking?> CreateBookingAsync(Booking booking);
    Task<Booking?> GetByIdAsync(int id);
    Task<Booking?> GetByCodeAsync(string bookingCode);
    Task<IEnumerable<Booking>> GetByFarmerAsync(string farmerId);
    Task<IEnumerable<Booking>> GetByOwnerAsync(int ownerId);
    Task<bool> CancelBookingAsync(int bookingId, string farmerId, string? reason);
    Task SyncBookingStatusesAsync();
    decimal CalculateTravelCost(double distanceKm);
    double EstimateDistance(ApplicationUser? farmer, Equipment? equipment);
}
