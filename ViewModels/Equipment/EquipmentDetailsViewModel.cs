using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Equipment;

public class EquipmentDetailsViewModel
{
    public Models.Equipment Equipment { get; set; } = null!;
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public bool IsOwner { get; set; }
}
