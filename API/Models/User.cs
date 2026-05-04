using System;
using System.ComponentModel.DataAnnotations;

namespace API.Models
{
    public class AppUser
    {
        public int Id { get; set; }

        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime DOB { get; set; }

        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required string EmergencyContact { get; set; }

        public string? MedicalBaseline { get; set; }

        [Range(40, 200)]
        public double Weight { get; set; }
        public required string BloodGroup { get; set; }

        public required string Password { get; set; }

        public string Role { get; set; } = "User"; // ✅ default role
        }
    }
