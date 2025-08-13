using SmartParking.API.Data;
using SmartParking.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace SmartParking.API.Services
{
    public class ParkingSpotService
    {
        private readonly ParkingContext _context;
        public ParkingSpotService(ParkingContext context)
        {
            _context = context;
        }

        public async Task<List<ParkingSpot>> GetSpotsByStructureIdAsync(int structureId)
        {
            return await _context.ParkingSpots
                .Where(s => s.ParkingStructureId == structureId)
                .ToListAsync();
        }

        public async Task AddSpotAsync(ParkingSpot spot)
        {
            _context.ParkingSpots.Add(spot);
            await _context.SaveChangesAsync();
        }
        public async Task<ParkingSpot> GetSpotByIdAsync(int id)
        {
            return await _context.ParkingSpots.FindAsync(id);
        }

        public async Task DeleteSpotAsync(int id)
        {
            var spot = await _context.ParkingSpots.FindAsync(id);
            if (spot != null)
            {
                _context.ParkingSpots.Remove(spot);
                await _context.SaveChangesAsync();
            }
        }
        public async Task UpdateSpotAsync(ParkingSpot spot)
        {
            var existingSpot = await _context.ParkingSpots.FindAsync(spot.Id);
            if (existingSpot == null)
                throw new InvalidOperationException("Parking spot not found.");

            // Update the properties you want to allow changes for
            existingSpot.Name = spot.Name;
            existingSpot.PricePerHour = spot.PricePerHour;
            existingSpot.IsAvailable = spot.IsAvailable;
            // Add/update any additional fields as needed

            // Optionally handle related fields like Details, etc.
            // existingSpot.Details = spot.Details;

            await _context.SaveChangesAsync();
        }


    }
}
