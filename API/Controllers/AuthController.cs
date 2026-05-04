using System;

namespace API.Controllers;
using Microsoft.AspNetCore.Mvc;
using API.Data;
using API.DTOs;
using API.Models;
using System.Linq;

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 SIGNUP (REGISTER)
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            // Validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check existing email
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                return BadRequest(new { message = "Email already exists" });
            }

            // Create user
            var user = new AppUser
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                DOB = dto.DOB,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                EmergencyContact = dto.EmergencyContact,
                MedicalBaseline = dto.MedicalBaseline ?? string.Empty,
                Weight = dto.Weight,
                BloodGroup = dto.BloodGroup,
                Password = dto.Password,
                //Role = dto.Role ?? "User" // Default to "User" if not provided
            };

            // Save
            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "User Registered Successfully" });
        }

        // 🔹 LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            // Validation
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check user
            var user = _context.Users
                .FirstOrDefault(u => u.Email == dto.Email &&
                                     u.Password == dto.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid Email or Password" });
            }

            return Ok(new
            {
                message = "Login Successful",
                user.Id,
                user.FirstName,
                
            });
        }
    }


