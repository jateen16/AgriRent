using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AgricultureEquipmentRental.ViewModels.Account;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full Name is required.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email Address is required.")]
    [EmailAddress(ErrorMessage = "Invalid Email Address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone Number is required.")]
    [Phone(ErrorMessage = "Invalid Phone Number.")]
    [Display(Name = "Phone Number")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Confirm Password")]
    [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a role.")]
    public string Role { get; set; } = string.Empty; // "Farmer", "Owner", "Organization"

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Village name is required.")]
    public string Village { get; set; } = string.Empty;

    [Required(ErrorMessage = "Taluka name is required.")]
    public string Taluka { get; set; } = string.Empty;

    [Required(ErrorMessage = "District name is required.")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "State name is required.")]
    public string State { get; set; } = "Maharashtra";

    [Required(ErrorMessage = "Pincode is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be exactly 6 digits.")]
    public string Pincode { get; set; } = string.Empty;

    [Display(Name = "Profile Photo")]
    public IFormFile? ProfileImage { get; set; }
}
