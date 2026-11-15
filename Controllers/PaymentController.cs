using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AgricultureEquipmentRental.Interfaces;
using AgricultureEquipmentRental.Models;
using AgricultureEquipmentRental.Models.Enums;
using AgricultureEquipmentRental.ViewModels.Payment;

namespace AgricultureEquipmentRental.Controllers;

[Authorize]
public class PaymentController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IBookingService _bookingService;
    private readonly IPdfInvoiceService _pdfInvoiceService;
    private readonly UserManager<ApplicationUser> _userManager;

    public PaymentController(
        IPaymentService paymentService,
        IBookingService bookingService,
        IPdfInvoiceService pdfInvoiceService,
        UserManager<ApplicationUser> userManager)
    {
        _paymentService = paymentService;
        _bookingService = bookingService;
        _pdfInvoiceService = pdfInvoiceService;
        _userManager = userManager;
    }

    [HttpGet]
    [Route("Payment/Checkout/{id?}")]
    public async Task<IActionResult> Checkout(int? id, int? bookingId)
    {
        var targetBookingId = id ?? bookingId ?? 0;
        var booking = await _bookingService.GetByIdAsync(targetBookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        if (booking.Status == BookingStatus.Pending)
        {
            TempData["ErrorMessage"] = "This booking request is awaiting owner approval. You can pay once the owner approves it.";
            return RedirectToAction("Details", "Booking", new { id = targetBookingId });
        }

        if (booking.Status != BookingStatus.PaymentPending && booking.Status != BookingStatus.Approved)
        {
            TempData["ErrorMessage"] = "This booking is not pending payment.";
            return RedirectToAction("Details", "Booking", new { id = targetBookingId });
        }

        var model = new CheckoutViewModel
        {
            BookingId = targetBookingId,
            Booking = booking,
            Amount = booking.TotalAmount,
            PaymentMethod = "UPI",
            SimulateSuccess = true
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(CheckoutViewModel model)
    {
        var booking = await _bookingService.GetByIdAsync(model.BookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var payment = await _paymentService.ProcessPaymentAsync(
            model.BookingId,
            user.Id,
            model.Amount,
            model.PaymentMethod,
            model.SimulateSuccess
        );

        if (model.SimulateSuccess)
        {
            TempData["SuccessMessage"] = "Payment processed successfully! Your booking is now confirmed.";
            return RedirectToAction(nameof(Receipt), new { bookingId = model.BookingId });
        }
        else
        {
            TempData["ErrorMessage"] = "Payment transaction was declined or failed as requested in simulation.";
            return RedirectToAction(nameof(Failed), new { bookingId = model.BookingId });
        }
    }

    [HttpGet]
    [Route("Payment/Receipt/{id?}")]
    public async Task<IActionResult> Receipt(int? id, int? bookingId)
    {
        var targetBookingId = id ?? bookingId ?? 0;
        var booking = await _bookingService.GetByIdAsync(targetBookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && booking.Owner.UserId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var payment = await _paymentService.GetByBookingIdAsync(targetBookingId);
        if (payment == null || payment.PaymentStatus != PaymentStatus.Successful)
        {
            return RedirectToAction("Details", "Booking", new { id = targetBookingId });
        }

        var model = new PaymentReceiptViewModel
        {
            Booking = booking,
            Payment = payment,
            QRCodePath = booking.QRCodePath
        };

        return View(model);
    }

    [HttpGet]
    [Route("Payment/Failed/{id?}")]
    public async Task<IActionResult> Failed(int? id, int? bookingId)
    {
        var targetBookingId = id ?? bookingId ?? 0;
        var booking = await _bookingService.GetByIdAsync(targetBookingId);
        if (booking == null) return NotFound();

        var payment = await _paymentService.GetByBookingIdAsync(targetBookingId);
        ViewBag.Payment = payment;

        return View(booking);
    }

    [HttpGet]
    [Route("Payment/DownloadInvoice/{id?}")]
    public async Task<IActionResult> DownloadInvoice(int? id, int? bookingId)
    {
        var targetBookingId = id ?? bookingId ?? 0;
        var booking = await _bookingService.GetByIdAsync(targetBookingId);
        if (booking == null) return NotFound();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        if (booking.FarmerId != user.Id && booking.Owner.UserId != user.Id && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var payment = await _paymentService.GetByBookingIdAsync(targetBookingId);
        if (payment == null)
        {
            // If payment record not created yet, create a simulated successful record for PDF invoice rendering
            payment = new Payment
            {
                BookingId = booking.BookingId,
                UserId = booking.FarmerId,
                Amount = booking.TotalAmount + booking.AdditionalCharges,
                PaymentMethod = "Online / Simulated Gateway",
                TransactionId = $"TXN-{booking.BookingCode}",
                PaymentStatus = PaymentStatus.Successful,
                PaymentDate = booking.CreatedAt
            };
        }

        var pdfBytes = _pdfInvoiceService.GenerateInvoicePdf(booking, payment);
        return File(pdfBytes, "application/pdf", $"AgriRent_Invoice_{booking.BookingCode}.pdf");
    }
}
