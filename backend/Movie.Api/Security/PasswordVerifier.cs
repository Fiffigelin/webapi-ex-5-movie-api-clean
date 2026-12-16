using Microsoft.AspNetCore.Identity;
using Movie.Contracts;
using Movie.Core.Models;

namespace MovieApi.Security;

public class PasswordVerifier : IPasswordVerifier
{
  private readonly PasswordHasher<UserProfile> hasher = new();

  public bool Verify(UserProfile user, string password) =>
    hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
