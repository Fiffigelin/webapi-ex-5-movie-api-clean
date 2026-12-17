using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Authorize]
public class SecureDataController : ControllerBase
{
  [HttpGet]
  public IActionResult GetSecureData() =>
      Ok(new
      {
        Message = $"Grattis {User.Identity?.Name}, du har nått en skyddad endpoint!"
      });
}