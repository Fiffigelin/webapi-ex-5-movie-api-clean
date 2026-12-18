using Microsoft.AspNetCore.Identity;
using Movie.Core.DomainContracts;
using Movie.Core.Models.Auth;

namespace Movie.Data.Security;

public class PasswordVerifier : IPasswordVerifier
{
  private readonly PasswordHasher<Authenticated> hasher = new();

  public bool Verify(Authenticated user, string password) =>
    hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
