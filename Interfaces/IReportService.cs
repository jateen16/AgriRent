using System;
using System.Threading.Tasks;

namespace AgricultureEquipmentRental.Interfaces;

public interface IReportService
{
    Task<byte[]> GenerateBookingsExcelReportAsync(DateTime? fromDate, DateTime? toDate);
    Task<byte[]> GenerateBookingsCsvReportAsync(DateTime? fromDate, DateTime? toDate);
    Task<byte[]> GenerateBookingsPdfReportAsync(DateTime? fromDate, DateTime? toDate);
    Task<byte[]> GenerateRevenuePdfReportAsync(DateTime? fromDate, DateTime? toDate);
    Task<byte[]> GenerateEquipmentUtilizationExcelReportAsync();
}
