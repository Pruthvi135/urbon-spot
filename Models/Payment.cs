using System;

namespace SmartParking.API.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public string PaymentProvider { get; set; }              // e.g., "Stripe", "Razorpay"
        public string ProviderPaymentId { get; set; }             // Payment gateway transaction ID
        public string Status { get; set; }                         // "Pending", "Success", "Failed"
        public DateTime? PaymentDate { get; set; }                 // Date/time payment was completed
    }
}
