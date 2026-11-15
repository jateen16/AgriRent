using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Controllers;

[Authorize(Roles = "Organization")]
public class OrganizationController : OwnerController
{
    public OrganizationController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEquipmentService equipmentService,
        IBookingService bookingService)
        : base(context, userManager, equipmentService, bookingService)
    {
    }
}
