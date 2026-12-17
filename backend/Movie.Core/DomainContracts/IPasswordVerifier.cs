using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IPasswordVerifier
{
  bool Verify(UserProfile user, string password);
}
