using System;

namespace SmartParking.API.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ParkingSpotId { get; set; }
        public ParkingSpot ParkingSpot { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public string VehicleNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public decimal Amount { get; set; }                       // Calculated total amount
        public string Status { get; set; }                        // "Booked", "Paid", "Cancelled"
        public string PaymentId { get; set; }

        // Calculate amount based on PricePerHour and booking duration.
        public void CalculateAmount()
        {
            if (ParkingSpot == null)
            {
                throw new InvalidOperationException("ParkingSpot must be loaded for amount calculation.");
            }

            var duration = EndTime - StartTime;
            var totalHours = Math.Ceiling(duration.TotalHours);
            if (totalHours <= 0)
                totalHours = 1; // Minimum charge is 1 hour

            Amount = ParkingSpot.PricePerHour * (decimal)totalHours;
        }
    }
}
