using AutoMapper;
using LeaveManagement.DTOs;
using LeaveManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;
    private readonly IMapper _mapper;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        AuthService service,
        IMapper mapper,
        ILogger<AuthController> logger)
    {
        _service = service;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var user = await _service.RegisterAsync(dto);

        if (user == null)
        {
            return Conflict(new ApiResponse<object>
            {
                Success = false,
                Message = "A user with this email already exists.",
                Data = null
            });
        }

        var response = new ApiResponse<object>
        {
            Success = true,
            Message = "User registered successfully.",
            Data = new
            {
                user.Id,
                user.Email,
                user.Role
            }
        };

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _service.LoginAsync(dto);

        if (result == null)
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid email or password.",
                Data = null
            });
        }

        return Ok(new ApiResponse<LoginResponseDto>
        {
            Success = true,
            Message = "Login successful.",
            Data = result
        });
    }
}