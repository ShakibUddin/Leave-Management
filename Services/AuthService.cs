using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LeaveManagement.DTOs;
using LeaveManagement.Entities;
using LeaveManagement.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace LeaveManagement.Services;

public class AuthService
{
    private readonly UserRepository _repository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        UserRepository repository,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _repository = repository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<User?> RegisterAsync(RegisterDto dto)
    {
        _logger.LogInformation(
            "Registering user with email {Email}",
            dto.Email);

        var existingUser =
            await _repository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            _logger.LogWarning(
                "Registration failed: email {Email} already exists",
                dto.Email);

            return null;
        }

        var passwordHash =
            BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = passwordHash,
            Role = "Employee"
        };

        var createdUser =
            await _repository.CreateAsync(user);

        _logger.LogInformation(
            "User {UserId} registered successfully",
            createdUser.Id);

        return createdUser;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        _logger.LogInformation(
            "Login attempt for {Email}",
            dto.Email);

        var user =
            await _repository.GetByEmailAsync(dto.Email);

        if (user == null)
        {
            _logger.LogWarning(
                "Login failed for {Email}",
                dto.Email);

            return null;
        }

        var passwordValid =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!passwordValid)
        {
            _logger.LogWarning(
                "Login failed for {Email}",
                dto.Email);

            return null;
        }

        var token = GenerateToken(user);

        _logger.LogInformation(
            "User {UserId} logged in successfully",
            user.Id);

        return new LoginResponseDto
        {
            Token = token
        };
    }

    private string GenerateToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");

        var key = jwtSettings["Key"]
            ?? throw new InvalidOperationException(
                "JWT Key is not configured.");

        var issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException(
                "JWT Issuer is not configured.");

        var audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException(
                "JWT Audience is not configured.");

        var expiresInMinutes =
            int.Parse(
                jwtSettings["ExpiresInMinutes"]
                ?? "60");

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),

            new Claim(
                ClaimTypes.Email,
                user.Email),

            new Claim(
                ClaimTypes.Role,
                user.Role)
        };

        var securityKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

        var credentials =
            new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                expiresInMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}