using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgricultureEquipmentRental.Interfaces;

namespace AgricultureEquipmentRental.Controllers;

[Authorize(Roles = "Admin,Owner,Organization")]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet]
    public IActionResult Index(DateTime? fromDate, DateTime? toDate)
    {
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        return View();
    }

    [HttpGet]
    public IActionResult BookingReport(DateTime? fromDate, DateTime? toDate)
    {
        return RedirectToAction(nameof(Index), new { fromDate, toDate });
    }

    [HttpGet]
    public async Task<IActionResult> ExportBookingsPdf(DateTime? fromDate, DateTime? toDate)
    {
        var fileBytes = await _reportService.GenerateBookingsPdfReportAsync(fromDate, toDate);
        var fileName = $"AgriRent_Bookings_{DateTime.UtcNow:yyyyMMddHHmm}.pdf";
        return File(fileBytes, "application/pdf", fileName);
    }

    [HttpGet]
    public async Task<IActionResult> ExportBookingsExcel(DateTime? fromDate, DateTime? toDate)
    {
        var fileBytes = await _reportService.GenerateBookingsExcelReportAsync(fromDate, toDate);
        var fileName = $"AgriRent_Bookings_{DateTime.UtcNow:yyyyMMddHHmm}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    [HttpGet]
    public async Task<IActionResult> ExportBookingsCsv(DateTime? fromDate, DateTime? toDate)
    {
        var fileBytes = await _reportService.GenerateBookingsCsvReportAsync(fromDate, toDate);
        var fileName = $"AgriRent_Bookings_{DateTime.UtcNow:yyyyMMddHHmm}.csv";
        return File(fileBytes, "text/csv", fileName);
    }

    [HttpGet]
    public async Task<IActionResult> ExportRevenuePdf(DateTime? fromDate, DateTime? toDate)
    {
        var fileBytes = await _reportService.GenerateRevenuePdfReportAsync(fromDate, toDate);
        var fileName = $"AgriRent_Revenue_{DateTime.UtcNow:yyyyMMddHHmm}.pdf";
        return File(fileBytes, "application/pdf", fileName);
    }

    [HttpGet]
    public async Task<IActionResult> ExportEquipmentExcel()
    {
        var fileBytes = await _reportService.GenerateEquipmentUtilizationExcelReportAsync();
        var fileName = $"AgriRent_Fleet_Utilization_{DateTime.UtcNow:yyyyMMddHHmm}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}
