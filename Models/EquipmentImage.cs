using System;

namespace AgricultureEquipmentRental.Models;

public class EquipmentImage
{
    public int ImageId { get; set; }

    public int EquipmentId { get; set; }
    public virtual Equipment Equipment { get; set; } = null!;

    public string ImagePath { get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
