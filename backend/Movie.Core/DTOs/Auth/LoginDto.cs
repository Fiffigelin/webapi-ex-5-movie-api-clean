using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs.Auth;

public class LoginDto
{
  [Required(ErrorMessage = "Ange din e-post.")]
  [EmailAddress(ErrorMessage = "Ogiltig e-postadress.")]
  public string Email { get; set; } = string.Empty;

  [Required(ErrorMessage = "Ange ditt lösenord.")]
  public string Password { get; set; } = string.Empty;
}
