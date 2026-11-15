using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Home;

public class HomeIndexViewModel
{
    public int TotalEquipmentCount { get; set; }
    public int TotalFarmersCount { get; set; }
    public int TotalChcCount { get; set; }
    public int TotalDistrictsCount { get; set; }

    public List<EquipmentCategory> Categories { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Equipment> FeaturedEquipment { get; set; } = new();
    public List<AgricultureEquipmentRental.Models.Review> RecentTestimonials { get; set; } = new();
}
