using Microsoft.AspNetCore.Mvc;
using SmartParking.API.Models;
using SmartParking.API.Services;
using System;
using System.Threading.Tasks;

namespace SmartParking.API.Controllers
{
    [ApiController]
    [Route("api/booking")]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _service;

        public BookingController(BookingService service)
        {
            _service = service;
        }

        [HttpPost("book")]
        public async Task<IActionResult> Book([FromBody] BookingRequest request)
        {
            try
            {
                var booking = await _service.CreateBookingAsync(
                    request.UserId, request.ParkingSpotId,
                    request.VehicleNumber, request.StartTime, request.EndTime);
                return Ok(booking);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetUserBookings(int userId)
        {
            var bookings = await _service.GetUserBookingsAsync(userId);
            return Ok(bookings);
        }
    }

    public class BookingRequest
    {
        public int UserId { get; set; }
        public int ParkingSpotId { get; set; }
        public string VehicleNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
