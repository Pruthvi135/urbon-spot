using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Models;
using System;
using System.Threading.Tasks;

namespace SmartParking.API.Services
{
    public class PaymentService
    {
        private readonly ParkingContext _context;
        private readonly EmailService _emailService;

        public PaymentService(ParkingContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<Payment> CreatePaymentAsync(int bookingId, string provider)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking not found.");

            var payment = new Payment
            {
                BookingId = booking.Id,
                PaymentProvider = provider,
                Status = "Pending"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return payment;
        }

        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status, string providerPaymentId = null)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null) return false;

            payment.Status = status;
            payment.ProviderPaymentId = providerPaymentId;
            payment.PaymentDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            if (status == "Success")
            {
                var booking = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.ParkingSpot)
                    .FirstOrDefaultAsync(b => b.Id == payment.BookingId);

                if (booking != null)
                {
                    booking.Status = "Paid";
                    await _context.SaveChangesAsync();

                    var subject = "Booking Payment Confirmation - Smart Parking";
                    var body = $@"
                        <p>Dear {booking.User.Name},</p>
                        <p>Your payment for the booking:</p>
                        <ul>
                            <li><b>Spot:</b> {booking.ParkingSpot.Name}</li>
                            <li><b>Vehicle:</b> {booking.VehicleNumber}</li>
                            <li><b>Start Time:</b> {booking.StartTime}</li>
                            <li><b>End Time:</b> {booking.EndTime}</li>
                            <li><b>Amount:</b> ₹{booking.Amount}</li>
                        </ul>
                        <p>Thank you for using Smart Parking!</p>";

                    try
                    {
                        await _emailService.SendEmailAsync(booking.User.Email, subject, body);
                    }
                    catch
                    {
                        // Log error but do not fail payment confirmation
                    }
                }
            }

            return true;
        }
    }
}
