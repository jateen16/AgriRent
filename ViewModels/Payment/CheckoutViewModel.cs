using System.ComponentModel.DataAnnotations;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Payment;

public class CheckoutViewModel
{
    public int BookingId { get; set; }
    public AgricultureEquipmentRental.Models.Booking? Booking { get; set; }

    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Please select a payment method.")]
    [Display(Name = "Payment Method")]
    public string PaymentMethod { get; set; } = "UPI"; // "UPI", "DebitCard", "CreditCard", "NetBanking", "CashOnDelivery"

    [Display(Name = "UPI ID / VPA")]
    public string? UpiId { get; set; }

    [Display(Name = "Card Number")]
    public string? CardNumber { get; set; }

    [Display(Name = "Name on Card")]
    public string? CardHolderName { get; set; }

    [Display(Name = "Expiry (MM/YY)")]
    public string? ExpiryDate { get; set; }

    [Display(Name = "CVV")]
    public string? Cvv { get; set; }

    [Display(Name = "Simulate Outcome")]
    public bool SimulateSuccess { get; set; } = true;
}
