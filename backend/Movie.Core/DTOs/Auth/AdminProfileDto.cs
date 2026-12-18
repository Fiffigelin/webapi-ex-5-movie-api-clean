using System;

namespace Movie.Core.DTOs.Auth;

public class AdminProfileDto
{
  public Guid Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
}