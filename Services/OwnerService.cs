using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SmartParking.API.Services
{
    public class OwnerService
    {
        private readonly ParkingContext _context;
        public OwnerService(ParkingContext context)
        {
            _context = context;
        }

        public async Task<List<ParkingStructure>> GetStructuresByOwnerAsync(int ownerId)
        {
            return await _context.ParkingStructures
                .Include(s => s.Spots)
                .Where(s => s.OwnerId == ownerId)
                .ToListAsync();
        }

        public async Task<ParkingStructure> AddStructureAsync(ParkingStructure structure, int ownerId)
        {
            structure.OwnerId = ownerId;
            _context.ParkingStructures.Add(structure);
            await _context.SaveChangesAsync();
            return structure;
        }

        public async Task<bool> UpdateStructureAsync(ParkingStructure structure, int ownerId)
        {
            var entity = await _context.ParkingStructures
                .FirstOrDefaultAsync(s => s.Id == structure.Id && s.OwnerId == ownerId);

            if (entity == null) return false;

            entity.Name = structure.Name;
            entity.Location = structure.Location;
            entity.Latitude = structure.Latitude;
            entity.Longitude = structure.Longitude;
            entity.TypeOfVehicle = structure.TypeOfVehicle;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStructureAsync(int id, int ownerId)
        {
            var entity = await _context.ParkingStructures
                .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);

            if (entity == null) return false;

            _context.ParkingStructures.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ParkingSpot>> GetSpotsByStructureAsync(int structureId)
        {
            return await _context.ParkingSpots
                .Where(s => s.ParkingStructureId == structureId)
                .ToListAsync();
        }

        public async Task<ParkingSpot> AddSpotAsync(ParkingSpot spot)
        {
            spot.IsAvailable = true;
            spot.Status = "Available";
            _context.ParkingSpots.Add(spot);
            await _context.SaveChangesAsync();
            return spot;
        }

        public async Task<bool> UpdateSpotAsync(ParkingSpot spot, int ownerId)
        {
            var entity = await _context.ParkingSpots
                .Include(s => s.ParkingStructure)
                .FirstOrDefaultAsync(s => s.Id == spot.Id);

            if (entity == null || entity.ParkingStructure.OwnerId != ownerId)
                return false;

            entity.Name = spot.Name;
            entity.PricePerHour = spot.PricePerHour;
            entity.Status = spot.Status;
            entity.IsAvailable = spot.Status == "Available";

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSpotAsync(int id, int ownerId)
        {
            var spot = await _context.ParkingSpots
                .Include(s => s.ParkingStructure)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (spot == null || spot.ParkingStructure.OwnerId != ownerId)
                return false;

            _context.ParkingSpots.Remove(spot);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Booking>> GetBookingsForOwnerAsync(int ownerId)
        {
            var structureIds = await _context.ParkingStructures
                .Where(s => s.OwnerId == ownerId)
                .Select(s => s.Id)
                .ToListAsync();

            return await _context.Bookings
                .Include(b => b.ParkingSpot)
                .Include(b => b.User)
                .Where(b => structureIds.Contains(b.ParkingSpot.ParkingStructureId))
                .ToListAsync();
        }
    }
}
