using System.ComponentModel.DataAnnotations;

namespace AgricultureEquipmentRental.ViewModels.Account;

public class ForgotPasswordViewModel
{
    [Required(ErrorMessage = "Email Address is required.")]
    [EmailAddress(ErrorMessage = "Invalid Email Address.")]
    public string Email { get; set; } = string.Empty;
}
