using System;

namespace Movie.Core.Models.Auth;

public class Profile
{
  public Guid AuthenticatedId { get; set; } // Direktkopplad till Authenticated
  public string Name { get; set; } = null!;

  public Authenticated Authenticated { get; set; } = null!;
}