using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Interfaces;

public interface IPdfInvoiceService
{
    byte[] GenerateInvoicePdf(Booking booking, Payment payment);
}
