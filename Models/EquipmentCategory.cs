using System.Collections.Generic;

namespace AgricultureEquipmentRental.Models;

public class EquipmentCategory
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconClass { get; set; } = "bi-tools"; // Default icon
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
