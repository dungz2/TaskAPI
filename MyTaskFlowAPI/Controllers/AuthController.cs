using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyTaskFlowAPI.Data;
using MyTaskFlowAPI.Services;
using MyTaskFlowAPI.Models;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;


namespace MyTaskFlowAPI.Controllers
{

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly JwtService _jwtService;

    public AuthController(ApplicationDbContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Email == request.Email);

        if (user == null)
            return Unauthorized("User not found");

        if (user.PasswordHash != request.Password)
            return Unauthorized("Wrong password");
        var token = _jwtService.GenerateToken(user);

        return Ok(new
        {
            token = token
        });
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] dynamic request)
    {
        try
        {
            string email = request.email;
            string password = request.password;
            string fullName = request.fullName;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
                return BadRequest("Email, password and fullName are required");

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
                return BadRequest("Email already exists");

            var newUser = new User
            {
                ID = Guid.NewGuid(),
                Email = email,
                PasswordHash = password, // TODO: Use BCrypt or other secure hashing
                FullName = fullName,
                GlobalRole = 2, // Regular user
                CreateAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Registration successful",
                userId = newUser.ID
            });
        }
        catch (Exception ex)
        {
            return BadRequest($"Registration failed: {ex.Message}");
        }
    }
}
}