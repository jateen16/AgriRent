using System.ComponentModel.DataAnnotations;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.ViewModels.Review;

public class ReviewCreateViewModel
{
    public int BookingId { get; set; }
    public int EquipmentId { get; set; }
    public AgricultureEquipmentRental.Models.Booking? Booking { get; set; }

    [Required(ErrorMessage = "Please select a star rating.")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
    [Display(Name = "Rating (1 to 5 Stars)")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "Please share your experience with this machinery.")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Review must be between 5 and 1000 characters.")]
    [Display(Name = "Your Review & Feedback")]
    public string ReviewText { get; set; } = string.Empty;
}
