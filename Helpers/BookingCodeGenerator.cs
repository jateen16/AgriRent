using System;

namespace AgricultureEquipmentRental.Helpers;

public static class BookingCodeGenerator
{
    public static string Generate(int bookingId)
    {
        var year = DateTime.UtcNow.Year;
        return $"AGR-{year}-{bookingId.ToString("D6")}";
    }
}
