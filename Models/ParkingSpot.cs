namespace SmartParking.API.Models
{
    public class ParkingSpot
    {
        public int Id { get; set; }
        public int ParkingStructureId { get; set; }              // Foreign key to structure
        public ParkingStructure? ParkingStructure { get; set; }

        public string Name { get; set; }                          // e.g. "A1", "B5"
        public bool IsAvailable { get; set; }
        public string Status { get; set; }                        // "Available", "Occupied", "Maintenance"
        public decimal PricePerHour { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
