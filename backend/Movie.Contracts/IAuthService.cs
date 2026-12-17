using Movie.Core.DTOs.Auth;

namespace Movie.Contracts;

public interface IAuthService
{
  Task<TokenDto?> LoginAsync(LoginDto dto);
  Task<UserProfileDto?> GetProfileAsync(Guid userId);
}
