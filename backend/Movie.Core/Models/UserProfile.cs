using System;

namespace Movie.Core.Models;

public class UserProfile
{
  public Guid Id { get; set; }
  public string Email { get; set; } = string.Empty;
  public string PasswordHash { get; set; } = string.Empty;
  public string Role { get; set; } = "Admin";
}