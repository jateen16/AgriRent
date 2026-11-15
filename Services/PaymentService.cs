using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Data;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;

namespace AgricultureEquipmentRental.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly IQRService _qrService;

    public PaymentService(ApplicationDbContext context, IQRService qrService)
    {
        _context = context;
        _qrService = qrService;
    }

    public async Task<Payment?> GetByBookingIdAsync(int bookingId)
    {
        return await _context.Payments
            .Include(p => p.User)
            .Include(p => p.Booking)
                .ThenInclude(b => b.Equipment)
            .FirstOrDefaultAsync(p => p.BookingId == bookingId);
    }

    public async Task<Payment> ProcessPaymentAsync(int bookingId, string userId, decimal amount, string paymentMethod, bool simulateSuccess)
    {
        var booking = await _context.Bookings
            .Include(b => b.Equipment)
            .Include(b => b.Owner)
                .ThenInclude(o => o.User)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking == null)
        {
            throw new InvalidOperationException("Booking not found.");
        }

        var transactionId = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()}";
        var status = simulateSuccess ? PaymentStatus.Successful : PaymentStatus.Failed;

        var payment = await _context.Payments.FirstOrDefaultAsync(p => p.BookingId == bookingId);
        if (payment == null)
        {
            payment = new Payment
            {
                BookingId = bookingId,
                UserId = userId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                TransactionId = transactionId,
                PaymentStatus = status,
                PaymentDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            _context.Payments.Add(payment);
        }
        else
        {
            payment.Amount = amount;
            payment.PaymentMethod = paymentMethod;
            payment.TransactionId = transactionId;
            payment.PaymentStatus = status;
            payment.PaymentDate = DateTime.UtcNow;
        }

        if (simulateSuccess)
        {
            var today = DateTime.UtcNow.Date;
            if (DateTime.Today > today) today = DateTime.Today;

            if (booking.StartDate.Date <= today && booking.EndDate.Date >= today)
            {
                booking.Status = BookingStatus.InUse;
                booking.PickupDate = DateTime.UtcNow;
                booking.Equipment.AvailabilityStatus = AvailabilityStatus.InUse;
            }
            else if (booking.EndDate.Date < today)
            {
                booking.Status = BookingStatus.Completed;
                booking.ReturnDate = booking.EndDate;
                booking.Equipment.AvailabilityStatus = AvailabilityStatus.Available;
            }
            else
            {
                booking.Status = BookingStatus.Confirmed;
            }
            booking.UpdatedAt = DateTime.UtcNow;

            // Generate Pickup Verification QR Code
            var qrPayload = $"AGRIRENT-VERIFY|Code:{booking.BookingCode}|BookingId:{booking.BookingId}|Farmer:{booking.FarmerId}|Machine:{booking.Equipment.EquipmentName}|Total:Rs.{amount}";
            var qrPath = _qrService.GenerateQRCodeImage(qrPayload, $"QR_{booking.BookingCode}");
            booking.QRCodePath = qrPath;

            // Notification to Farmer
            var farmerNotification = new Notification
            {
                UserId = userId,
                Title = "Payment Successful & Booking Confirmed!",
                Message = $"Your payment of ₹{amount:N2} for '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}) was successful. Your pickup QR pass is now ready.",
                Type = NotificationType.PaymentSuccessful,
                ReferenceUrl = $"/Payment/Receipt/{booking.BookingId}",
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(farmerNotification);

            // Notification to Owner
            var ownerNotification = new Notification
            {
                UserId = booking.Owner.UserId,
                Title = "Payment Received for Booking",
                Message = $"Payment of ₹{amount:N2} was received for '{booking.Equipment.EquipmentName}' (#{booking.BookingCode}). The booking is now confirmed for pickup on {booking.StartDate:dd MMM}.",
                Type = NotificationType.PaymentSuccessful,
                ReferenceUrl = $"/Owner/BookingRequests",
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(ownerNotification);
        }
        else
        {
            // Payment failed notification
            var failNotification = new Notification
            {
                UserId = userId,
                Title = "Payment Failed",
                Message = $"Your transaction of ₹{amount:N2} for booking #{booking.BookingCode} could not be processed. Please try again.",
                Type = NotificationType.PaymentFailed,
                ReferenceUrl = $"/Payment/Checkout/{booking.BookingId}",
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(failNotification);
        }

        await _context.SaveChangesAsync();
        return payment;
    }
}
