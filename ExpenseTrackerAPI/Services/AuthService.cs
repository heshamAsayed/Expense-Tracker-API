using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ExpenseTrackerAPI.Services;

public class AuthService
{
    private readonly AppDBContext _context;

    public AuthService(AppDBContext context)
    {
        _context = context;
    }

    public string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_SUPER_SECRET_KEY_1234567890_ABCDEF"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "ExpenseApi",
            audience: "ExpenseApiUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }



    public async Task<User?> ValidateUser(ValidateDTO VD)
    {
        var user = _context.users.FirstOrDefault(u => u.Email == VD.Email);
        if (user == null) return null;
        bool isValid = BCrypt.Net.BCrypt.Verify(VD.Password, user.PasswordHash);
        return isValid ? user : null;
    }
}