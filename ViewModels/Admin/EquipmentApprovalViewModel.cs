using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Admin;

public class EquipmentApprovalViewModel
{
    public List<AgricultureEquipmentRental.Models.Equipment> PendingEquipment { get; set; } = new();
}
