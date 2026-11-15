using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Owner;

public class OwnerDashboardViewModel
{
    public EquipmentOwner Owner { get; set; } = null!;
    public int TotalEquipment { get; set; }
    public int PendingEquipment { get; set; }
    public int NewBookingRequests { get; set; }
    public int ActiveRentals { get; set; }
    public int CompletedRentals { get; set; }
    public decimal TotalEarnings { get; set; }
    public decimal MonthlyEarnings { get; set; }

    public List<AgricultureEquipmentRental.Models.Booking> RecentBookings { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Equipment> MyEquipment { get; set; } = new();
}
