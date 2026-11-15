using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.ViewModels.Equipment;

public class EquipmentSearchViewModel
{
    public int? CategoryId { get; set; }
    public string? Location { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public OwnerType? OwnerType { get; set; }
    public string? SortBy { get; set; } // "PriceAsc", "PriceDesc", "Rating", "Newest"

    public List<SelectListItem> Categories { get; set; } = new();
    public List<Models.Equipment> EquipmentList { get; set; } = new();
}
