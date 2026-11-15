using System.ComponentModel.DataAnnotations;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.ViewModels.Owner;

public class OwnerRegistrationViewModel
{
    public int OwnerId { get; set; }

    [Required(ErrorMessage = "Please select an owner type.")]
    public OwnerType OwnerType { get; set; }

    [Display(Name = "Organization / CHC Name")]
    public string? OrganizationName { get; set; }

    [Display(Name = "Government Registration / License Number")]
    public string? GovRegistrationNumber { get; set; }

    [Required(ErrorMessage = "Please provide a description of your farm/hiring service.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Auto-Approve Bookings")]
    public bool AutoApproveBookings { get; set; }
}
