using System;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int BookingId { get; set; }
    public virtual Booking Booking { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Simulated";
    public string TransactionId { get; set; } = string.Empty;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
