using System;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Models;

public class Booking
{
    public int BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;

    public int EquipmentId { get; set; }
    public virtual Equipment Equipment { get; set; } = null!;

    public string FarmerId { get; set; } = string.Empty;
    public virtual ApplicationUser Farmer { get; set; } = null!;

    public int OwnerId { get; set; }
    public virtual EquipmentOwner Owner { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int NumberOfDays { get; set; }
    public decimal DailyRate { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AdditionalCharges { get; set; } = 0;
    public double DistanceKm { get; set; } = 0;
    public decimal TravelCost { get; set; } = 0;

    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string? RejectionReason { get; set; }
    public string? CancellationReason { get; set; }
    public string? DamageNotes { get; set; }
    public string? EquipmentConditionOnReturn { get; set; }

    public DateTime? PickupDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    
    public string? QRCodePath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Payment? Payment { get; set; }
    public virtual Review? Review { get; set; }
}
