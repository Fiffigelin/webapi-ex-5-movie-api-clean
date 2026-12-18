using System;

namespace Movie.Core.Models.Auth;

public class Authenticated
{
  public Guid Id { get; set; }
  public string Email { get; set; } = null!;
  public string PasswordHash { get; set; } = null!;
  public bool HasVerified { get; set; } = true;
  // I detta fall är den alltid true.
  // Egentligen borde den vara false by default men då detta är ett mindre api 
  // och detta är ett exempel har jag valt att förenkla det.
  // En feature hade kunnat vara att en super-user kan godkänna nya admin-profiler.
  public DateTimeOffset CreatedAt { get; set; }
  public short RoleId { get; set; }

  public Role Role { get; set; } = null!;
  public Profile? Profile { get; set; }
}