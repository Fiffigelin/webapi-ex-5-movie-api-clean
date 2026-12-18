using Movie.Core.Models.Auth;

namespace Movie.Core.DomainContracts;

public interface IPasswordVerifier
{
  bool Verify(Authenticated user, string password);
}
