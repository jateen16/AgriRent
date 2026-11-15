using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Farmer;

public class FarmerDashboardViewModel
{
    public ApplicationUser Farmer { get; set; } = null!;
    public int ActiveBookingsCount { get; set; }
    public int PendingBookingsCount { get; set; }
    public int CompletedRentalsCount { get; set; }
    public decimal TotalSpent { get; set; }

    public List<AgricultureEquipmentRental.Models.Booking> RecentBookings { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Equipment> RecommendedEquipment { get; set; } = new();
}
