using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.ViewModels.Equipment;

public class EquipmentEditViewModel
{
    public int EquipmentId { get; set; }

    [Required(ErrorMessage = "Equipment Category is required.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }
    public List<SelectListItem> Categories { get; set; } = new();

    [Required(ErrorMessage = "Equipment Name is required.")]
    [Display(Name = "Equipment Name")]
    public string EquipmentName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Brand is required.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model is required.")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "Manufacturing Year is required.")]
    [Range(1990, 2026, ErrorMessage = "Please enter a valid year between 1990 and 2026.")]
    [Display(Name = "Manufacturing Year")]
    public int ManufacturingYear { get; set; }

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Daily Rental Price is required.")]
    [Range(1, 100000, ErrorMessage = "Daily rate must be between ₹1 and ₹1,00,000.")]
    [Display(Name = "Daily Rental Rate (₹)")]
    public decimal DailyRate { get; set; }

    [Required(ErrorMessage = "Weekly Rental Price is required.")]
    [Range(1, 500000, ErrorMessage = "Weekly rate must be between ₹1 and ₹5,00,000.")]
    [Display(Name = "Weekly Rental Rate (₹)")]
    public decimal WeeklyRate { get; set; }

    [Required(ErrorMessage = "Security Deposit is required.")]
    [Range(0, 500000, ErrorMessage = "Deposit must be a positive number.")]
    [Display(Name = "Security Deposit (₹)")]
    public decimal SecurityDeposit { get; set; }

    [Required(ErrorMessage = "Location address is required.")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Village is required.")]
    public string Village { get; set; } = string.Empty;

    [Required(ErrorMessage = "Taluka is required.")]
    public string Taluka { get; set; } = string.Empty;

    [Required(ErrorMessage = "District is required.")]
    public string District { get; set; } = string.Empty;

    [Required(ErrorMessage = "State is required.")]
    public string State { get; set; } = "Maharashtra";

    [Required(ErrorMessage = "Pincode is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be 6 digits.")]
    public string Pincode { get; set; } = string.Empty;

    [Display(Name = "Availability Status")]
    public AvailabilityStatus AvailabilityStatus { get; set; }

    public List<EquipmentImage> ExistingImages { get; set; } = new();
    public List<int> DeleteImageIds { get; set; } = new();

    [Display(Name = "Upload New Images")]
    public List<IFormFile> NewImages { get; set; } = new();
}
