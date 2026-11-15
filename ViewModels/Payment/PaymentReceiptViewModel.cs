using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Payment;

public class PaymentReceiptViewModel
{
    public Models.Payment Payment { get; set; } = null!;
    public Models.Booking Booking { get; set; } = null!;
    public string? QRCodePath { get; set; }
}
