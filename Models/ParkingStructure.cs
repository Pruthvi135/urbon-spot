    namespace SmartParking.API.Models
    {
        public class ParkingStructure
        {
            public int Id { get; set; }
            public int OwnerId { get; set; }
            public User? Owner { get; set; }

            public string Name { get; set; }
            public string Location { get; set; }                   // Address or description
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public string TypeOfVehicle { get; set; }               // "TwoWheeler", "FourWheeler", "Both"

            public ICollection<ParkingSpot> Spots { get; set; } = new List<ParkingSpot>();

    }
}
