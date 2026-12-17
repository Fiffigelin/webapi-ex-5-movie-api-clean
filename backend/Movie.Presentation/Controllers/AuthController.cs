using System.Security.Claims;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Auth;

namespace Movie.Presentation.Controllers;

[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
  private readonly IServiceManager _service;

  public AuthController(IServiceManager service)
  {
    _service = service;
  }

  /// <summary>
  /// Loggar in med e-post och lösenord.
  /// </summary>
  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<ActionResult<TokenDto>> Login(LoginDto dto)
  {
    var token = await _service.AuthService.LoginAsync(dto);

    return token is null ? Unauthorized() : Ok(token);
  }

  /// <summary>
  /// Hämtar profildata för inloggad admin.
  /// I ett större projekt skulle denna ligga i en egen UserProfileController.
  /// </summary>
  /// <returns>UserProfileDto</returns>
  [Authorize]
  [HttpGet("profile")]
  public async Task<ActionResult<UserProfileDto>> GetProfile()
  {
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (!Guid.TryParse(userIdClaim, out var userId))
      return Unauthorized();

    var profile = await _service.AuthService.GetProfileAsync(userId);

    return profile is null ? NotFound() : Ok(profile);
  }

  /// <summary>
  /// Loggar ut inloggad användare
  /// </summary>
  [HttpPost("logout")]
  public IActionResult LogOut()
  {
    return Ok();
  }
}
