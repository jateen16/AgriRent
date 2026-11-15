using System.Collections.Generic;

namespace AgricultureEquipmentRental.ViewModels.Owner;

public class EarningsViewModel
{
    public decimal TotalEarnings { get; set; }
    public decimal MonthlyEarnings { get; set; }
    public int TotalBookings { get; set; }
    public int CompletedRentals { get; set; }
    public int PendingRentals { get; set; }

    public List<EquipmentEarningItem> EquipmentBreakdown { get; set; } = new();

    // Chart.js data
    public List<string> MonthlyLabels { get; set; } = new();
    public List<decimal> MonthlyRevenueData { get; set; } = new();
}

public class EquipmentEarningItem
{
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int TotalRentals { get; set; }
    public int TotalRentalDays { get; set; }
    public decimal TotalRevenue { get; set; }
}
