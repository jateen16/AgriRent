using System.Threading.Tasks;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Interfaces;

public interface IPaymentService
{
    Task<Payment> ProcessPaymentAsync(int bookingId, string userId, decimal amount, string paymentMethod, bool simulateSuccess);
    Task<Payment?> GetByBookingIdAsync(int bookingId);
}
