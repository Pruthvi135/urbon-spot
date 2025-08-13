using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartParking.API.Services
{
    public class BookingService
    {
        private readonly ParkingContext _context;
        public BookingService(ParkingContext context)
        {
            _context = context;
        }

        public async Task<bool> IsSpotAvailable(int spotId, DateTime start, DateTime end)
        {
            return !await _context.Bookings.AnyAsync(b =>
               b.ParkingSpotId == spotId &&
               b.Status != "Cancelled" &&
               ((start >= b.StartTime && start < b.EndTime)
               || (end > b.StartTime && end <= b.EndTime)
               || (start <= b.StartTime && end >= b.EndTime)));
        }

        public async Task<Booking> CreateBookingAsync(int userId, int spotId, string vehicleNumber, DateTime start, DateTime end)
        {
            var spot = await _context.ParkingSpots.FindAsync(spotId);
            if (spot == null) throw new Exception("Parking spot not found.");

            var isAvailable = await IsSpotAvailable(spotId, start, end);

            if (!isAvailable)
                throw new Exception("Spot unavailable for the selected time period.");

            var booking = new Booking
            {
                UserId = userId,
                ParkingSpotId = spotId,
                VehicleNumber = vehicleNumber,
                StartTime = start,
                EndTime = end,
                Status = "Booked",
                ParkingSpot = spot
            };

            booking.CalculateAmount();

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return booking;
        }

        public async Task<List<Booking>> GetUserBookingsAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.ParkingSpot)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.StartTime)
                .ToListAsync();
        }
    }
}
