using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Helpers;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _context;

    public BookingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CheckAvailabilityAsync(int equipmentId, DateTime startDate, DateTime endDate, int? excludeBookingId = null)
    {
        // 1. Equipment must exist and be Approved and not in Maintenance or Inactive
        var equipment = await _context.Equipment.FindAsync(equipmentId);
        if (equipment == null) return false;
        if (equipment.VerificationStatus != VerificationStatus.Approved) return false;
        if (equipment.AvailabilityStatus == AvailabilityStatus.Maintenance || equipment.AvailabilityStatus == AvailabilityStatus.Inactive) return false;

        // 2. Dates must be valid
        if (startDate.Date < DateTime.UtcNow.Date) return false;
        if (endDate.Date < startDate.Date) return false;

        // 3. Check for overlapping active bookings
        var activeStatuses = new[] {
            BookingStatus.Pending, BookingStatus.Approved, BookingStatus.PaymentPending,
            BookingStatus.Confirmed, BookingStatus.PickedUp, BookingStatus.InUse
        };

        var query = _context.Bookings.Where(b =>
            b.EquipmentId == equipmentId &&
            activeStatuses.Contains(b.Status) &&
            b.StartDate.Date <= endDate.Date &&
            b.EndDate.Date >= startDate.Date);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.BookingId != excludeBookingId.Value);
        }

        bool hasOverlap = await query.AnyAsync();
        return !hasOverlap;
    }

    public async Task<Booking?> CreateBookingAsync(Booking booking)
    {
        var equipment = await _context.Equipment
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(e => e.EquipmentId == booking.EquipmentId);

        if (equipment == null) return null;

        // Verify availability
        bool isAvailable = await CheckAvailabilityAsync(booking.EquipmentId, booking.StartDate, booking.EndDate);
        if (!isAvailable) return null;

        // Set rates and pricing from verified equipment data
        booking.OwnerId = equipment.OwnerId;
        booking.DailyRate = equipment.DailyRate;
        booking.SecurityDeposit = equipment.SecurityDeposit;

        // Calculate days (inclusive)
        var days = (int)(booking.EndDate.Date - booking.StartDate.Date).TotalDays + 1;
        if (days < 1) days = 1;

        booking.NumberOfDays = days;
        booking.SubTotal = days * equipment.DailyRate;
        booking.DistanceKm = Math.Max(0, booking.DistanceKm);
        booking.TravelCost = CalculateTravelCost(booking.DistanceKm);
        booking.TotalAmount = booking.SubTotal + booking.TravelCost + equipment.SecurityDeposit;
        booking.AdditionalCharges = 0;
        booking.CreatedAt = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        // Check CHC Auto-Approve rule
        if (equipment.Owner.AutoApproveBookings)
        {
            booking.Status = BookingStatus.PaymentPending;
        }
        else
        {
            booking.Status = BookingStatus.Pending;
        }

        // Temporary code before ID generation
        booking.BookingCode = $"AGR-{DateTime.UtcNow.Year}-TEMP";

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        // Update with permanent unique formatted BookingCode
        booking.BookingCode = BookingCodeGenerator.Generate(booking.BookingId);
        await _context.SaveChangesAsync();

        // Notification to Owner
        var ownerNotification = new Notification
        {
            UserId = equipment.Owner.UserId,
            Title = equipment.Owner.AutoApproveBookings ? "Booking Auto-Approved" : "New Booking Request Received",
            Message = equipment.Owner.AutoApproveBookings
                ? $"Booking #{booking.BookingCode} for '{equipment.EquipmentName}' was auto-approved. Awaiting farmer payment."
                : $"You received a new booking request #{booking.BookingCode} for '{equipment.EquipmentName}' from {booking.StartDate:dd MMM} to {booking.EndDate:dd MMM}.",
            Type = NotificationType.BookingReceived,
            ReferenceUrl = $"/Owner/BookingRequests",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(ownerNotification);

        // Notification to Farmer
        var farmerNotification = new Notification
        {
            UserId = booking.FarmerId,
            Title = equipment.Owner.AutoApproveBookings ? "Booking Ready for Payment!" : "Booking Request Submitted",
            Message = equipment.Owner.AutoApproveBookings
                ? $"Your booking #{booking.BookingCode} for '{equipment.EquipmentName}' has been auto-approved! Please complete payment to confirm."
                : $"Your booking request #{booking.BookingCode} for '{equipment.EquipmentName}' has been submitted. The owner will review it shortly.",
            Type = equipment.Owner.AutoApproveBookings ? NotificationType.BookingApproved : NotificationType.BookingReceived,
            ReferenceUrl = equipment.Owner.AutoApproveBookings ? $"/Payment/Checkout/{booking.BookingId}" : $"/Booking/Details/{booking.BookingId}",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(farmerNotification);

        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        await SyncBookingStatusesAsync();
        return await _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Images)
            .Include(b => b.Farmer)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .Include(b => b.Payment)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.BookingId == id);
    }

    public async Task<Booking?> GetByCodeAsync(string bookingCode)
    {
        await SyncBookingStatusesAsync();
        return await _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Include(b => b.Farmer)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .Include(b => b.Payment)
            .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);
    }

    public async Task<IEnumerable<Booking>> GetByFarmerAsync(string farmerId)
    {
        await SyncBookingStatusesAsync();
        return await _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Images)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .Include(b => b.Payment)
            .Include(b => b.Review)
            .Where(b => b.FarmerId == farmerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Booking>> GetByOwnerAsync(int ownerId)
    {
        await SyncBookingStatusesAsync();
        return await _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Include(b => b.Farmer)
            .Include(b => b.Payment)
            .Where(b => b.OwnerId == ownerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> CancelBookingAsync(int bookingId, string farmerId, string? reason)
    {
        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Owner)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.FarmerId == farmerId);

        if (booking == null) return false;

        // Can only cancel if not picked up / in use / completed
        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.PaymentPending && booking.Status != BookingStatus.Approved)
        {
            return false;
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancellationReason = reason ?? "Cancelled by farmer";
        booking.UpdatedAt = DateTime.UtcNow;

        // Notify Owner
        var notification = new Notification
        {
            UserId = booking.Owner.UserId,
            Title = "Booking Cancelled",
            Message = $"Booking #{booking.BookingCode} for '{booking.Equipment.EquipmentName}' was cancelled by the farmer.",
            Type = NotificationType.BookingRejected,
            ReferenceUrl = "/Owner/BookingRequests",
            CreatedAt = DateTime.UtcNow
        };
        _context.Notifications.Add(notification);

        await _context.SaveChangesAsync();
        return true;
    }

    public const decimal DefaultTravelRatePerKm = 20.00m; // Rs. 20 per km

    public decimal CalculateTravelCost(double distanceKm)
    {
        if (distanceKm <= 0) return 0m;
        return Math.Round((decimal)distanceKm * DefaultTravelRatePerKm, 2);
    }

    public double EstimateDistance(ApplicationUser? farmer, Equipment? equipment)
    {
        if (farmer == null || equipment == null) return 10.0;

        if (!string.IsNullOrWhiteSpace(farmer.Pincode) && !string.IsNullOrWhiteSpace(equipment.Pincode) &&
            farmer.Pincode.Trim().Equals(equipment.Pincode.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return 5.0; // Same postal area
        }

        if (!string.IsNullOrWhiteSpace(farmer.Village) && !string.IsNullOrWhiteSpace(equipment.Village) &&
            farmer.Village.Trim().Equals(equipment.Village.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return 5.0; // Same village
        }

        if (!string.IsNullOrWhiteSpace(farmer.Taluka) && !string.IsNullOrWhiteSpace(equipment.Taluka) &&
            farmer.Taluka.Trim().Equals(equipment.Taluka.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return 15.0; // Same taluka
        }

        if (!string.IsNullOrWhiteSpace(farmer.District) && !string.IsNullOrWhiteSpace(equipment.District) &&
            farmer.District.Trim().Equals(equipment.District.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return 35.0; // Same district
        }

        return 50.0; // Inter-district
    }

    public async Task SyncBookingStatusesAsync()
    {
        var today = DateTime.UtcNow.Date;
        if (DateTime.Today > today) today = DateTime.Today;

        // 1. Confirmed / PickedUp bookings that are in the date range -> transition to InUse
        var inUseBookings = await _context.Bookings
            .Include(b => b.Equipment)
            .Where(b => (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.PickedUp)
                        && b.StartDate.Date <= today
                        && b.EndDate.Date >= today)
            .ToListAsync();

        foreach (var b in inUseBookings)
        {
            b.Status = BookingStatus.InUse;
            b.PickupDate ??= DateTime.UtcNow;
            b.UpdatedAt = DateTime.UtcNow;
            if (b.Equipment != null)
            {
                b.Equipment.AvailabilityStatus = AvailabilityStatus.InUse;
            }
        }

        // 2. Active bookings whose end date has passed -> transition to Completed
        var completedBookings = await _context.Bookings
            .Include(b => b.Equipment)
            .Where(b => (b.Status == BookingStatus.Confirmed
                         || b.Status == BookingStatus.PickedUp
                         || b.Status == BookingStatus.InUse)
                        && b.EndDate.Date < today)
            .ToListAsync();

        foreach (var b in completedBookings)
        {
            b.Status = BookingStatus.Completed;
            b.ReturnDate ??= b.EndDate;
            b.EquipmentConditionOnReturn ??= "Rental duration concluded per schedule.";
            b.UpdatedAt = DateTime.UtcNow;
            if (b.Equipment != null)
            {
                bool hasOtherInUse = await _context.Bookings.AnyAsync(other =>
                    other.EquipmentId == b.EquipmentId &&
                    other.BookingId != b.BookingId &&
                    other.Status == BookingStatus.InUse &&
                    other.StartDate.Date <= today &&
                    other.EndDate.Date >= today);

                if (!hasOtherInUse)
                {
                    b.Equipment.AvailabilityStatus = AvailabilityStatus.Available;
                }
            }
        }

        if (inUseBookings.Count > 0 || completedBookings.Count > 0)
        {
            await _context.SaveChangesAsync();
        }
    }
}
