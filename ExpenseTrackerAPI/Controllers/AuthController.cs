using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Models;
using ExpenseTrackerAPI.Services;
using Microsoft.AspNetCore.Mvc;
namespace ExpenseTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(AuthService _authService, AppDBContext _context) : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register(RegisterDto Dto)
        {
            var user = new User
            {
                Name = Dto.Name,
                Email = Dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Dto.Password)
            };

            _context.users.Add(user);
            _context.SaveChanges();
            return Ok("User created");
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authService.ValidateUser(new
                ValidateDTO
            {
                Email = dto.Email,
                Password = dto.Password
            });

            if (user == null) return Unauthorized("Invalid credentials");
            var token = _authService.GenerateToken(user);

            return Ok(new ResponseLoginDto
            {
                Name = user.Name,
                Email = user.Email,
                Token = token
            });

        }

    }
}