using System;
using System.Collections.Generic;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Models;

public class Equipment
{
    public int EquipmentId { get; set; }
    
    public int OwnerId { get; set; }
    public virtual EquipmentOwner Owner { get; set; } = null!;

    public int CategoryId { get; set; }
    public virtual EquipmentCategory Category { get; set; } = null!;

    public string EquipmentName { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int ManufacturingYear { get; set; }
    public string Description { get; set; } = string.Empty;

    public decimal DailyRate { get; set; }
    public decimal WeeklyRate { get; set; }
    public decimal SecurityDeposit { get; set; }

    public string Location { get; set; } = string.Empty;
    public string Village { get; set; } = string.Empty;
    public string Taluka { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.Available;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<EquipmentImage> Images { get; set; } = new List<EquipmentImage>();
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
