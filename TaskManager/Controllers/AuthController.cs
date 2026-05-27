using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.DTO.Requests;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;

    public AuthController(IUserRepository userRepository, IAuthService authService)
    {
        _userRepository = userRepository;
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return BadRequest(new { success = false, message = "Email and password are required" });

        var emailLower = req.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(emailLower);
        if (user == null)
            return Unauthorized(new { success = false, message = "Invalid credentials" });

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized(new { success = false, message = "Invalid credentials" });

        var token = _authService.GenerateToken(user);
        return Ok(new { success = true, data = new { token, user.Email, user.Name } });
    }
}
