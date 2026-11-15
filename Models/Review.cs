using System;

namespace AgricultureEquipmentRental.Models;

public class Review
{
    public int ReviewId { get; set; }

    public int BookingId { get; set; }
    public virtual Booking Booking { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public int EquipmentId { get; set; }
    public virtual Equipment Equipment { get; set; } = null!;

    public int Rating { get; set; } // 1 to 5
    public string ReviewText { get; set; } = string.Empty;
    public bool IsApproved { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
