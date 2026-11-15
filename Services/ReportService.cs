using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    private IQueryable<Booking> GetFilteredBookings(DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Bookings
            .Include(b => b.Equipment)
                .ThenInclude(e => e.Category)
            .Include(b => b.Farmer)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .Include(b => b.Payment)
            .AsQueryable();

        if (fromDate.HasValue)
        {
            query = query.Where(b => b.CreatedAt >= fromDate.Value.Date);
        }
        if (toDate.HasValue)
        {
            var endOfDay = toDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(b => b.CreatedAt <= endOfDay);
        }

        return query.OrderByDescending(b => b.CreatedAt);
    }

    public async Task<byte[]> GenerateBookingsExcelReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var bookings = await GetFilteredBookings(fromDate, toDate).ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Bookings Report");

        // Title Block
        worksheet.Cell(1, 1).Value = "AgriRent - Agricultural Equipment Bookings Report";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;
        worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#2E7D32");

        worksheet.Cell(2, 1).Value = $"Generated on: {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC | Total Records: {bookings.Count}";
        worksheet.Cell(2, 1).Style.Font.FontSize = 9;
        worksheet.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;

        // Table Headers
        string[] headers = {
            "Booking Code", "Equipment Name", "Category", "Farmer Name", "Farmer Phone",
            "Owner / CHC", "Start Date", "End Date", "Days", "Daily Rate (₹)",
            "Rent SubTotal (₹)", "Distance (km)", "Travel Cost (₹)", "Security Deposit (₹)", "Additional Charges (₹)", "Total Amount (₹)",
            "Status", "Created Date"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(4, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2E7D32");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        // Data Rows
        int row = 5;
        foreach (var b in bookings)
        {
            worksheet.Cell(row, 1).Value = b.BookingCode;
            worksheet.Cell(row, 2).Value = b.Equipment.EquipmentName;
            worksheet.Cell(row, 3).Value = b.Equipment.Category.CategoryName;
            worksheet.Cell(row, 4).Value = b.Farmer.FullName;
            worksheet.Cell(row, 5).Value = b.Farmer.PhoneNumber ?? "-";
            worksheet.Cell(row, 6).Value = b.Owner.OrganizationName ?? b.Owner.User.FullName;
            worksheet.Cell(row, 7).Value = b.StartDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 8).Value = b.EndDate.ToString("yyyy-MM-dd");
            worksheet.Cell(row, 9).Value = b.NumberOfDays;
            worksheet.Cell(row, 10).Value = b.DailyRate;
            worksheet.Cell(row, 11).Value = b.SubTotal;
            worksheet.Cell(row, 12).Value = b.DistanceKm;
            worksheet.Cell(row, 13).Value = b.TravelCost;
            worksheet.Cell(row, 14).Value = b.SecurityDeposit;
            worksheet.Cell(row, 15).Value = b.AdditionalCharges;
            worksheet.Cell(row, 16).Value = b.TotalAmount + b.AdditionalCharges;
            worksheet.Cell(row, 17).Value = b.Status.ToString();
            worksheet.Cell(row, 18).Value = b.CreatedAt.ToString("yyyy-MM-dd HH:mm");

            // Alternate row shading
            if (row % 2 == 0)
            {
                worksheet.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F0");
            }

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> GenerateBookingsCsvReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        var bookings = await GetFilteredBookings(fromDate, toDate).ToListAsync();

        var records = bookings.Select(b => new
        {
            BookingCode = b.BookingCode,
            EquipmentName = b.Equipment.EquipmentName,
            Category = b.Equipment.Category.CategoryName,
            FarmerName = b.Farmer.FullName,
            FarmerPhone = b.Farmer.PhoneNumber,
            OwnerName = b.Owner.OrganizationName ?? b.Owner.User.FullName,
            StartDate = b.StartDate.ToString("yyyy-MM-dd"),
            EndDate = b.EndDate.ToString("yyyy-MM-dd"),
            Days = b.NumberOfDays,
            DailyRate = b.DailyRate,
            SubTotal = b.SubTotal,
            DistanceKm = b.DistanceKm,
            TravelCost = b.TravelCost,
            SecurityDeposit = b.SecurityDeposit,
            AdditionalCharges = b.AdditionalCharges,
            TotalAmount = b.TotalAmount + b.AdditionalCharges,
            Status = b.Status.ToString(),
            CreatedAt = b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
        });

        using var memoryStream = new MemoryStream();
        using (var writer = new StreamWriter(memoryStream))
        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
        {
            await csv.WriteRecordsAsync(records);
            await writer.FlushAsync();
        }

        return memoryStream.ToArray();
    }

    public async Task<byte[]> GenerateBookingsPdfReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var bookings = await GetFilteredBookings(fromDate, toDate)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var totalAmount = bookings.Sum(b => b.TotalAmount + b.AdditionalCharges);
        var totalDeposits = bookings.Sum(b => b.SecurityDeposit);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                // Header
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("AgriRent - Equipment Bookings Audit Report").FontSize(18).Bold().FontColor("#2E7D32");
                        col.Item().Text($"Period: {(fromDate.HasValue ? fromDate.Value.ToString("dd MMM yyyy") : "All Time")} to {(toDate.HasValue ? toDate.Value.ToString("dd MMM yyyy") : "Present")}").FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().Text($"Generated: {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC").FontSize(8).FontColor(Colors.Grey.Medium);
                        col.Item().Text($"Total Bookings: {bookings.Count}").Bold().FontSize(12).FontColor("#2E7D32");
                    });
                });

                // Content
                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Metrics Row
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Total Bookings Registered").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"{bookings.Count} Bookings").Bold().FontSize(12);
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Total Booking Value").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"₹{totalAmount:N2}").Bold().FontSize(12).FontColor("#2E7D32");
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Security Deposits Processed").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"₹{totalDeposits:N2}").Bold().FontSize(12);
                        });
                    });

                    col.Item().PaddingTop(15);

                    // Table
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(40);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(80);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background("#2E7D32").Padding(4).Text("Booking #").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Equipment").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Farmer").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Owner / CHC").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Start Date").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Days").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Rent (₹)").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Deposit (₹)").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Status").Bold().FontColor(Colors.White);
                        });

                        if (bookings.Count == 0)
                        {
                            table.Cell().ColumnSpan(9).Padding(10).AlignCenter().Text("No bookings found matching the selected criteria.").Italic().FontColor(Colors.Grey.Medium);
                        }
                        else
                        {
                            foreach (var b in bookings)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.BookingCode ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Equipment?.EquipmentName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Farmer?.FullName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Owner?.OrganizationName ?? b.Owner?.User?.FullName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.StartDate.ToString("dd MMM yy"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(b.NumberOfDays.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text($"₹{b.SubTotal:N0}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text($"₹{b.SecurityDeposit:N0}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Status.ToString());
                            }
                        }
                    });
                });

                // Footer
                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text("AgriRent Management Information System | Confidential").FontSize(7).FontColor(Colors.Grey.Medium);
                    row.RelativeItem().AlignRight().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });
        });

        using var memoryStream = new MemoryStream();
        document.GeneratePdf(memoryStream);
        return memoryStream.ToArray();
    }

    public async Task<byte[]> GenerateRevenuePdfReportAsync(DateTime? fromDate, DateTime? toDate)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var bookings = await GetFilteredBookings(fromDate, toDate)
            .Where(b => b.Status == BookingStatus.Completed || b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.InUse)
            .ToListAsync();

        var totalRevenue = bookings.Sum(b => b.SubTotal + b.AdditionalCharges);
        var totalDeposits = bookings.Sum(b => b.SecurityDeposit);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                // Header
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("AgriRent - Platform Revenue & Financial Report").FontSize(18).Bold().FontColor("#2E7D32");
                        col.Item().Text($"Period: {(fromDate.HasValue ? fromDate.Value.ToString("dd MMM yyyy") : "All Time")} to {(toDate.HasValue ? toDate.Value.ToString("dd MMM yyyy") : "Present")}").FontSize(9).FontColor(Colors.Grey.Medium);
                    });

                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().Text($"Generated: {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC").FontSize(8).FontColor(Colors.Grey.Medium);
                        col.Item().Text($"Total Revenue: ₹{totalRevenue:N2}").Bold().FontSize(12).FontColor("#2E7D32");
                    });
                });

                // Content
                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Metrics Row
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Total Completed & Active Hires").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"{bookings.Count} Bookings").Bold().FontSize(12);
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Gross Rental Income").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"₹{totalRevenue:N2}").Bold().FontSize(12).FontColor("#2E7D32");
                        });
                        row.ConstantItem(10);
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                        {
                            c.Item().Text("Security Deposits Held/Processed").FontSize(8).FontColor(Colors.Grey.Medium);
                            c.Item().Text($"₹{totalDeposits:N2}").Bold().FontSize(12);
                        });
                    });

                    col.Item().PaddingTop(15);

                    // Table
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(80);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(40);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(70);
                            columns.ConstantColumn(80);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Background("#2E7D32").Padding(4).Text("Booking #").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Equipment").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Farmer").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Owner / CHC").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Start Date").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Days").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Rent (₹)").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).AlignRight().Text("Deposit (₹)").Bold().FontColor(Colors.White);
                            h.Cell().Background("#2E7D32").Padding(4).Text("Status").Bold().FontColor(Colors.White);
                        });

                        if (bookings.Count == 0)
                        {
                            table.Cell().ColumnSpan(9).Padding(10).AlignCenter().Text("No revenue transactions found matching the selected criteria.").Italic().FontColor(Colors.Grey.Medium);
                        }
                        else
                        {
                            foreach (var b in bookings)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.BookingCode ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Equipment?.EquipmentName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Farmer?.FullName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Owner?.OrganizationName ?? b.Owner?.User?.FullName ?? "N/A");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.StartDate.ToString("dd MMM yy"));
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(b.NumberOfDays.ToString());
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text($"₹{b.SubTotal:N0}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text($"₹{b.SecurityDeposit:N0}");
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(b.Status.ToString());
                            }
                        }
                    });
                });

                // Footer
                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text("AgriRent Management Information System | Confidential").FontSize(7).FontColor(Colors.Grey.Medium);
                    row.RelativeItem().AlignRight().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" of ");
                        x.TotalPages();
                    });
                });
            });
        });

        using var memoryStream = new MemoryStream();
        document.GeneratePdf(memoryStream);
        return memoryStream.ToArray();
    }

    public async Task<byte[]> GenerateEquipmentUtilizationExcelReportAsync()
    {
        var equipmentList = await _context.Equipment
            .Include(e => e.Category)
            .Include(e => e.Owner)
                .ThenInclude(o => o.User)
            .Include(e => e.Bookings)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Fleet Utilization");

        worksheet.Cell(1, 1).Value = "AgriRent - Equipment Fleet Utilization & Revenue Report";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;
        worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.FromHtml("#2E7D32");

        string[] headers = {
            "ID", "Equipment Name", "Category", "Brand", "Model", "Owner / CHC", "Owner Type",
            "District", "Daily Rate (₹)", "Weekly Rate (₹)", "Times Rented", "Total Days In-Use",
            "Total Rental Earnings (₹)", "Verification Status", "Current Availability"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(3, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2E7D32");
        }

        int row = 4;
        foreach (var eq in equipmentList)
        {
            var completed = eq.Bookings.Where(b => b.Status == BookingStatus.Completed).ToList();
            var totalDays = completed.Sum(b => b.NumberOfDays);
            var totalEarned = completed.Sum(b => b.SubTotal + b.AdditionalCharges);

            worksheet.Cell(row, 1).Value = eq.EquipmentId;
            worksheet.Cell(row, 2).Value = eq.EquipmentName;
            worksheet.Cell(row, 3).Value = eq.Category.CategoryName;
            worksheet.Cell(row, 4).Value = eq.Brand;
            worksheet.Cell(row, 5).Value = eq.Model;
            worksheet.Cell(row, 6).Value = eq.Owner.OrganizationName ?? eq.Owner.User.FullName;
            worksheet.Cell(row, 7).Value = eq.Owner.OwnerType.ToString();
            worksheet.Cell(row, 8).Value = eq.District;
            worksheet.Cell(row, 9).Value = eq.DailyRate;
            worksheet.Cell(row, 10).Value = eq.WeeklyRate;
            worksheet.Cell(row, 11).Value = completed.Count;
            worksheet.Cell(row, 12).Value = totalDays;
            worksheet.Cell(row, 13).Value = totalEarned;
            worksheet.Cell(row, 14).Value = eq.VerificationStatus.ToString();
            worksheet.Cell(row, 15).Value = eq.AvailabilityStatus.ToString();

            if (row % 2 == 0)
            {
                worksheet.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F0");
            }
            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
