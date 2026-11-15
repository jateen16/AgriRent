using System;
using System.Collections.Generic;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Models;

public class EquipmentOwner
{
    public int OwnerId { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public OwnerType OwnerType { get; set; }
    public string? OrganizationName { get; set; }
    public string? GovRegistrationNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Pending;
    public bool AutoApproveBookings { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
    public virtual ICollection<Booking> BookingsReceived { get; set; } = new List<Booking>();
}
