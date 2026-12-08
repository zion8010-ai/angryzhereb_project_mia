using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using mia3.Data;
using mia3.DTOs;
using mia3.Models;
using mia3.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Microsoft.AspNetCore.Authorization;

namespace mia3.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly MongoDbClient _db;
    private readonly IJwtTokenService _tokenService;
    private readonly IConfiguration _config;

    public AuthController(MongoDbClient db, IJwtTokenService tokenService, IConfiguration config)
    {
        _db = db;
        _tokenService = tokenService;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var existing = await _db.Users.Find(u => u.Username == dto.Username).FirstOrDefaultAsync();
        if (existing != null)
            return BadRequest("Користувач із таким логіном уже існує.");

        var role = dto.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "User";

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = HashPassword(dto.Password),
            Role = role
        };

        await _db.Users.InsertOneAsync(user);
        return Ok(new { Message = "Користувача зареєстровано", user.Id, user.Username, user.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var hash = HashPassword(dto.Password);
        var user = await _db.Users.Find(u => u.Username == dto.Username && u.PasswordHash == hash).FirstOrDefaultAsync();
        if (user == null)
            return Unauthorized("Невірний логін або пароль.");

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        var refreshDays = int.Parse(_config["Jwt:RefreshTokenDays"] ?? "7");

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);

        await _db.Users.ReplaceOneAsync(u => u.Id == user.Id, user);

        return Ok(new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
    {
        ClaimsPrincipal principal;
        try
        {
            principal = _tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
        }
        catch
        {
            return BadRequest("Невалідний Access Token.");
        }

        var username = principal.Identity?.Name;
        var user = await _db.Users.Find(u => u.Username == username).FirstOrDefaultAsync();

        if (user == null || user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiry <= DateTime.UtcNow)
            return Unauthorized("Refresh Token недійсний або протермінований.");

        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();
        var refreshDays = int.Parse(_config["Jwt:RefreshTokenDays"] ?? "7");

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(refreshDays);
        await _db.Users.ReplaceOneAsync(u => u.Id == user.Id, user);

        return Ok(new TokenResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken
        });
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}