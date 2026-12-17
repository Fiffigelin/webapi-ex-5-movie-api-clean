using Microsoft.AspNetCore.Identity;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Security;

public class PasswordVerifier : IPasswordVerifier
{
  private readonly PasswordHasher<UserProfile> hasher = new();

  public bool Verify(UserProfile user, string password) =>
    hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
