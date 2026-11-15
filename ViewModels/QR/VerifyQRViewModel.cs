namespace AgricultureEquipmentRental.ViewModels.QR;

public class VerifyQRViewModel
{
    public string? BookingCode { get; set; }
    public Models.Booking? Booking { get; set; }
    public bool HasSearched { get; set; }
    public bool IsValid { get; set; }
    public string? Message { get; set; }
}
