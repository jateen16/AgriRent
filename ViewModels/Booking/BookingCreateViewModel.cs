using System;
using System.ComponentModel.DataAnnotations;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Booking;

public class BookingCreateViewModel
{
    public int EquipmentId { get; set; }
    public AgricultureEquipmentRental.Models.Equipment? Equipment { get; set; }

    [Required(ErrorMessage = "Rental start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rental Start Date")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date.AddDays(1);

    [Required(ErrorMessage = "Rental end date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Rental Return Date")]
    public DateTime EndDate { get; set; } = DateTime.UtcNow.Date.AddDays(2);

    public int NumberOfDays { get; set; } = 2;
    public decimal DailyRate { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal SubTotal { get; set; }

    [Display(Name = "Estimated Transit / Delivery Distance (km)")]
    [Range(0, 1000, ErrorMessage = "Distance must be between 0 and 1000 km.")]
    public double DistanceKm { get; set; } = 10;

    public decimal TravelRatePerKm { get; set; } = 20.00m;
    public decimal TravelCost { get; set; } = 200.00m;

    public decimal TotalAmount { get; set; }
}
