using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartParking.API.Data;
using SmartParking.API.Models;
using SmartParking.API.Services;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace SmartParking.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ParkingContext _context;
        private readonly EmailService _emailService;

        public AuthController(ParkingContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        private string GenerateSecureOtp()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            int value = BitConverter.ToInt32(bytes, 0) % 900000 + 100000;
            return Math.Abs(value).ToString("D6");  // 6 digits with leading zeros
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
                return BadRequest(new { message = "Email already registered." });

            var otp = GenerateSecureOtp();

            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Role = model.Role,
                OTP = otp,
                OTPGeneratedAt = DateTime.UtcNow,
                IsVerified = false
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var subject = "Your OTP Code";
            var body = $"<p>Your OTP code is: <b>{otp}</b></p><p>This code will expire in 5 minutes.</p>";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return Ok(new { message = "Registration complete! Please check your email for the OTP.", userId = user.Id });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp(VerifyOtpRequest model)
        {
            var user = await _context.Users.FindAsync(model.UserId);
            if (user == null) return NotFound(new { message = "User not found." });

            var isValid = user.OTP == model.OTP &&
                          (DateTime.UtcNow - user.OTPGeneratedAt).TotalMinutes < 5;

            if (!isValid)
                return BadRequest(new { message = "Invalid or expired OTP." });

            user.IsVerified = true;
            user.OTP = "";

            await _context.SaveChangesAsync();

            // Return user info (without JWT token)
            return Ok(new
            {
                message = "OTP Verified! Login successful.",
                userId = user.Id,
                role = user.Role,
                name = user.Name,
                email = user.Email
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null)
                return NotFound(new { message = "User not found." });

            // Generate OTP securely
            var otp = GenerateSecureOtp();

            user.OTP = otp;
            user.OTPGeneratedAt = DateTime.UtcNow;
            user.IsVerified = false;

            await _context.SaveChangesAsync();

            var subject = "Your OTP Code";
            var body = $"<p>Your OTP code is: <b>{otp}</b></p><p>This code will expire in 5 minutes.</p>";
            await _emailService.SendEmailAsync(user.Email, subject, body);

            return Ok(new { message = "OTP sent! Please check your email and verify.", userId = user.Id });
        }
    }

    // Request DTOs:
    public class RegisterRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "User";
    }

    public class VerifyOtpRequest
    {
        public int UserId { get; set; }
        public string OTP { get; set; } = "";
    }

    public class LoginRequest
    {
        public string Email { get; set; } = "";
    }
}
