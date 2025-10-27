using Bookstore.API.Models;
using Bookstore.DAL.Interfaces;
using Bookstore.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Bookstore.API.Controllers
{
    /// <summary>
    /// Very small authentication controller: register & login using simple password hashing (SHA256).
    /// For production use, use ASP.NET Identity or a secure password hashing algorithm (e.g., bcrypt/Argon2).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IUserRepository userRepo, ILogger<AuthController> logger)
        {
            _userRepo = userRepo;
            _logger = logger;
        }

        //[HttpPost("register")]
        //public IActionResult Register([FromBody] User user)
        //{
        //    if (user == null) return BadRequest("User data required.");
        //    if (string.IsNullOrWhiteSpace(user.Email) || string.IsNullOrWhiteSpace(user.PasswordHash))
        //        return BadRequest("Email and password required (password in 'PasswordHash' field).");


        //    var hashed = HashPassword(user.PasswordHash);
        //    user.PasswordHash = hashed;
        //    user.CreatedAt = DateTime.UtcNow;

        //    var newId = _userRepo.AddUser(user);
        //    return CreatedAtAction(nameof(GetByEmail), new { email = user.Email }, new { UserId = newId });
        //}

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            if (dto == null) return BadRequest("Invalid request");
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.Username))
                return BadRequest("Username, email and password are required.");

            // Basic check if user exists
            var existing = _userRepo.GetUserByEmail(dto.Email.Trim());
            if (existing != null) return Conflict("Email already registered.");

            // Hash password server-side
            var hashed = HashPassword(dto.Password);

            var user = new User
            {
                Username = dto.Username.Trim(),
                Email = dto.Email.Trim(),
                PasswordHash = hashed,
                Role = "Customer",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            try
            {
                var newId = _userRepo.AddUser(user);
                if (newId <= 0) return StatusCode(500, "Failed to create user.");

                return CreatedAtAction(nameof(Register), new { userId = newId }, new { userId = newId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register failed");
                return StatusCode(500, "Server error");
            }
        }

        //[HttpPost("login")]
        //public IActionResult Login([FromBody] User login)
        //{
        //    if (login == null) return BadRequest("Login data required.");
        //    if (string.IsNullOrWhiteSpace(login.Email) || string.IsNullOrWhiteSpace(login.PasswordHash))
        //        return BadRequest("Email and password required.");

        //    var hashed = HashPassword(login.PasswordHash);
        //    var user = _userRepo.AuthenticateUser(login.Email, hashed);
        //    if (user == null) return Unauthorized();

        //    // For simplicity return basic user info. In production return JWT token.
        //    return Ok(new
        //    {
        //        user.UserId,
        //        user.Username,
        //        user.Email,
        //        user.Role
        //    });
        //}

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            if (dto == null) return BadRequest("Invalid request");
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Email and password required.");

            var hashed = HashPassword(dto.Password);
            try
            {
                var user = _userRepo.AuthenticateUser(dto.Email.Trim(), hashed);
                if (user == null) return Unauthorized();

                var result = new AuthResultDto
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    Role = user.Role
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed");
                return StatusCode(500, "Server error");
            }
        }


        [HttpGet("{email}")]
        public IActionResult GetByEmail(string email)
        {
            var user = _userRepo.GetUserByEmail(email);
            if (user == null) return NotFound();
            user.PasswordHash = "***"; // hide
            return Ok(user);
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
