using System.Collections.Generic;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Admin;

public class UserManagementViewModel
{
    public string? SelectedRole { get; set; }
    public string? SearchQuery { get; set; }
    public List<ApplicationUser> Users { get; set; } = new();
}
