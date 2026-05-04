using System;

namespace API.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DOB { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string EmergencyContact { get; set; }

        public string MedicalBaseline { get; set; }
        public double Weight { get; set; }
        public string BloodGroup { get; set; }

        public string Password { get; set; }

        public string Role { get; set; } = "User"; // ✅ default role
    }
}