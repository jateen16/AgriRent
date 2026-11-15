using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Admin;

public class AdminDashboardViewModel
{
    public int TotalFarmers { get; set; }
    public int TotalOwners { get; set; }
    public int TotalOrganizations { get; set; }
    public int TotalEquipment { get; set; }
    public int PendingEquipmentApprovals { get; set; }
    public int TotalBookings { get; set; }
    public int ActiveRentals { get; set; }
    public int CompletedRentals { get; set; }
    public decimal TotalRevenue { get; set; }
    public int PendingReviewsCount { get; set; }

    public List<ApplicationUser> RecentUsers { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Equipment> RecentEquipment { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Booking> RecentBookings { get; set; } = new();
}
