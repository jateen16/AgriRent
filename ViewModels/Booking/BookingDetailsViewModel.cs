using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Booking;

public class BookingDetailsViewModel
{
    public Models.Booking Booking { get; set; } = null!;
    public bool IsFarmer { get; set; }
    public bool IsOwner { get; set; }
    public bool IsAdmin { get; set; }
    public bool CanCancel { get; set; }
    public bool CanPay { get; set; }
    public bool CanReview { get; set; }
    public string? QRCodeImageBase64 { get; set; }
}
