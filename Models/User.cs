namespace SmartParking.API.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "User"; // "User" or "Owner"
        public string OTP { get; set; } = "";
        public DateTime OTPGeneratedAt { get; set; }
        public bool IsVerified { get; set; } = false;

        public ICollection<ParkingStructure> ParkingStructures { get; set; }
        public ICollection<Booking> Bookings { get; set; }

    }
}
