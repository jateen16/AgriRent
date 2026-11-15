using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Services;

public class PdfInvoiceService : IPdfInvoiceService
{
    public PdfInvoiceService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateInvoicePdf(Booking booking, Payment payment)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                // Header
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("AgriRent").FontSize(22).Bold().FontColor("#2E7D32");
                        col.Item().Text("Agricultural Equipment Rental Marketplace").FontSize(9).FontColor(Colors.Grey.Medium);
                        col.Item().Text("Government-Supported Farm Mechanization Hub").FontSize(8).FontColor(Colors.Grey.Medium);
                    });

                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().Text("TAX INVOICE / RECEIPT").FontSize(14).Bold().FontColor("#2E7D32");
                        col.Item().Text($"Invoice No: INV-{payment.PaymentId:D6}").FontSize(9).Bold();
                        col.Item().Text($"Date: {payment.PaymentDate:dd MMM yyyy, hh:mm tt}").FontSize(8);
                        col.Item().Text($"Transaction ID: {payment.TransactionId}").FontSize(8).FontColor(Colors.Grey.Darken2);
                    });
                });

                // Content
                page.Content().PaddingVertical(15).Column(col =>
                {
                    // Status Banner
                    col.Item().Background("#E8F5E9").Padding(10).Row(row =>
                    {
                        row.RelativeItem().Text($"Booking Reference: #{booking.BookingCode}").Bold().FontColor("#2E7D32");
                        row.RelativeItem().AlignRight().Text($"Payment Status: {payment.PaymentStatus} (PAID)").Bold().FontColor("#2E7D32");
                    });

                    col.Item().PaddingTop(15);

                    // Parties Details Grid
                    col.Item().Row(row =>
                    {
                        // Farmer / Customer
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                        {
                            c.Item().Text("BILLED TO (FARMER)").Bold().FontSize(9).FontColor("#2E7D32");
                            c.Item().Text(booking.Farmer.FullName).Bold();
                            c.Item().Text($"Phone: {booking.Farmer.PhoneNumber}");
                            c.Item().Text($"Email: {booking.Farmer.Email}");
                            c.Item().Text($"Address: {booking.Farmer.Village}, {booking.Farmer.Taluka}");
                            c.Item().Text($"{booking.Farmer.District}, {booking.Farmer.State} - {booking.Farmer.Pincode}");
                        });

                        row.ConstantItem(15);

                        // Owner / CHC Supplier
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(c =>
                        {
                            c.Item().Text("SERVICE PROVIDER / OWNER").Bold().FontSize(9).FontColor("#2E7D32");
                            c.Item().Text(booking.Owner.OrganizationName ?? booking.Owner.User.FullName).Bold();
                            c.Item().Text($"Type: {booking.Owner.OwnerType}");
                            if (!string.IsNullOrEmpty(booking.Owner.GovRegistrationNumber))
                            {
                                c.Item().Text($"Gov Reg No: {booking.Owner.GovRegistrationNumber}");
                            }
                            c.Item().Text($"Contact: {booking.Owner.User.PhoneNumber}");
                            c.Item().Text($"Location: {booking.Equipment.District}, {booking.Equipment.State}");
                        });
                    });

                    col.Item().PaddingTop(15);

                    // Rental Period & Machinery Info
                    col.Item().Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Machinery Details").Bold().FontSize(9);
                            c.Item().Text($"{booking.Equipment.EquipmentName} ({booking.Equipment.Brand} {booking.Equipment.Model})");
                            c.Item().Text($"Category: {booking.Equipment.Category.CategoryName}");
                        });

                        row.RelativeItem().AlignRight().Column(c =>
                        {
                            c.Item().Text("Rental Schedule").Bold().FontSize(9);
                            c.Item().Text($"{booking.StartDate:dd MMM yyyy} to {booking.EndDate:dd MMM yyyy}");
                            c.Item().Text($"Total Duration: {booking.NumberOfDays} Days").Bold();
                        });
                    });

                    col.Item().PaddingTop(15);

                    // Financial Items Table
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

                        // Header
                        table.Header(header =>
                        {
                            header.Cell().Background("#2E7D32").Padding(6).Text("#").Bold().FontColor(Colors.White);
                            header.Cell().Background("#2E7D32").Padding(6).Text("Item Description").Bold().FontColor(Colors.White);
                            header.Cell().Background("#2E7D32").Padding(6).AlignRight().Text("Rate").Bold().FontColor(Colors.White);
                            header.Cell().Background("#2E7D32").Padding(6).AlignRight().Text("Qty/Days").Bold().FontColor(Colors.White);
                            header.Cell().Background("#2E7D32").Padding(6).AlignRight().Text("Amount (₹)").Bold().FontColor(Colors.White);
                        });

                        // Row 1: Rental
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text("1");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text($"Equipment Rental - {booking.Equipment.EquipmentName}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.DailyRate:N0}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"{booking.NumberOfDays}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.SubTotal:N2}");

                        // Row 2: Distance Travel Cost if any
                        int itemIndex = 2;
                        if (booking.TravelCost > 0 || booking.DistanceKm > 0)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(itemIndex.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text($"Machinery Transit / Delivery ({booking.DistanceKm:N0} km @ ₹20/km)");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text("₹20");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"{booking.DistanceKm:N0} km");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.TravelCost:N2}");
                            itemIndex++;
                        }

                        // Security Deposit Row
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(itemIndex.ToString());
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text("Refundable Security Deposit (Returned upon machine inspection)");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.SecurityDeposit:N0}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text("1");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.SecurityDeposit:N2}");
                        itemIndex++;

                        // Additional charges if any
                        if (booking.AdditionalCharges > 0)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text(itemIndex.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).Text("Additional Return / Penalty Charges");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.AdditionalCharges:N0}");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text("1");
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6).AlignRight().Text($"₹{booking.AdditionalCharges:N2}");
                        }
                    });

                    // Summary Totals
                    col.Item().AlignRight().PaddingTop(10).Column(totals =>
                    {
                        totals.Item().Row(r =>
                        {
                            r.ConstantItem(150).Text("Rental Sub Total:").FontSize(9);
                            r.ConstantItem(100).AlignRight().Text($"₹{booking.SubTotal:N2}").FontSize(9);
                        });
                        if (booking.TravelCost > 0 || booking.DistanceKm > 0)
                        {
                            totals.Item().Row(r =>
                            {
                                r.ConstantItem(150).Text("Distance Travel Cost:").FontSize(9);
                                r.ConstantItem(100).AlignRight().Text($"₹{booking.TravelCost:N2}").FontSize(9);
                            });
                        }
                        totals.Item().Row(r =>
                        {
                            r.ConstantItem(150).Text("Security Deposit:").FontSize(9);
                            r.ConstantItem(100).AlignRight().Text($"₹{booking.SecurityDeposit:N2}").FontSize(9);
                        });
                        totals.Item().BorderTop(1).BorderColor(Colors.Grey.Medium).PaddingTop(3).Row(r =>
                        {
                            r.ConstantItem(150).Text("Total Amount Paid:").Bold().FontSize(11).FontColor("#2E7D32");
                            r.ConstantItem(100).AlignRight().Text($"₹{payment.Amount:N2}").Bold().FontSize(11).FontColor("#2E7D32");
                        });
                    });

                    col.Item().PaddingTop(20);

                    // Terms Note
                    col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(terms =>
                    {
                        terms.Item().Text("TERMS & CONDITIONS").Bold().FontSize(8).FontColor(Colors.Grey.Darken2);
                        terms.Item().Text("1. Machine must be returned on or before the agreed return date and time.").FontSize(7).FontColor(Colors.Grey.Medium);
                        terms.Item().Text("2. The security deposit will be refunded within 24 hours after physical verification of machinery.").FontSize(7).FontColor(Colors.Grey.Medium);
                        terms.Item().Text("3. Any damages incurred during rental operation are subject to assessment and deduction from security deposit.").FontSize(7).FontColor(Colors.Grey.Medium);
                    });
                });

                // Footer
                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text("AgriRent - Farm Equipment Rental Platform | This is a computer-generated tax invoice.").FontSize(7).FontColor(Colors.Grey.Medium);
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
}
