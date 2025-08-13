using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace SmartParking.API.Services
{
    public class ParkingStructureService
    {
        private readonly ParkingContext _context;
        public ParkingStructureService(ParkingContext context)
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
            // Don't accept Spots or Owner from frontend!
            structure.OwnerId = ownerId;
            structure.Spots.Clear();
            structure.Owner = null;
            _context.ParkingStructures.Add(structure);
            await _context.SaveChangesAsync();
            return structure;
        }

        public async Task<bool> UpdateStructureAsync(ParkingStructure updatedStructure, int ownerId)
        {
            var structure = await _context.ParkingStructures
                .FirstOrDefaultAsync(s => s.Id == updatedStructure.Id && s.OwnerId == ownerId);

            if (structure == null)
                return false;

            structure.Name = updatedStructure.Name;
            structure.Location = updatedStructure.Location;
            structure.Latitude = updatedStructure.Latitude;
            structure.Longitude = updatedStructure.Longitude;
            structure.TypeOfVehicle = updatedStructure.TypeOfVehicle;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteStructureAsync(int id, int ownerId)
        {
            var structure = await _context.ParkingStructures
                .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);

            if (structure == null)
                return false;

            _context.ParkingStructures.Remove(structure);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Booking>> GetBookingsForOwnerAsync(int ownerId)
        {
            var structureIds = await _context.ParkingStructures
                                        .Where(s => s.OwnerId == ownerId)
                                        .Select(s => s.Id)
                                        .ToListAsync();

            var bookings = await _context.Bookings
                                .Include(b => b.ParkingSpot)
                                .Include(b => b.User)
                                .Where(b => structureIds.Contains(b.ParkingSpot.ParkingStructureId))
                                .ToListAsync();

            return bookings;
        }
    }
}
