using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AgricultureEquipmentRental.ViewModels.Account;

public class ProfileViewModel
{
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty; // Read-only

    [Required(ErrorMessage = "Phone Number is required.")]
    [Phone(ErrorMessage = "Invalid Phone Number.")]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Village name is required.")]
    public string Village { get; set; } = string.Empty;

    [Required(ErrorMessage = "Taluka name is required.")]
    public string Taluka { get; set; } = string.Empty;

    [Required(ErrorMessage = "District name is required.")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "State name is required.")]
    public string State { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pincode is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be exactly 6 digits.")]
    public string Pincode { get; set; } = string.Empty;

    public string? ProfileImagePath { get; set; }

    [Display(Name = "Upload New Profile Photo")]
    public IFormFile? ProfileImage { get; set; }

    public bool IsVerified { get; set; }
    public bool IsActive { get; set; }
    public string Role { get; set; } = string.Empty;
}
