using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Auth;

namespace Movie.Services;

public class AuthService : IAuthService
{
  private readonly IUnitOfWork _unitOfWork;
  private readonly IPasswordVerifier _password;
  private readonly ITokenGenerator _tokens;

  public AuthService(IUnitOfWork unitOfWork, IPasswordVerifier passwordVerifier, ITokenGenerator tokenGenerator)
  {
    _unitOfWork = unitOfWork;
    _password = passwordVerifier;
    _tokens = tokenGenerator;
  }
  public async Task<UserProfileDto?> GetProfileAsync(Guid userId)
  {
    var user = await _unitOfWork.UserProfileRepository
        .FetchByIdAsync(userId);

    if (user is null)
      return null;

    return new UserProfileDto
    {
      Id = user.Id,
      Email = user.Email,
      Role = user.Role
    };
  }

  public async Task<TokenDto?> LoginAsync(LoginDto dto)
  {
    var user = await _unitOfWork.UserProfileRepository.FetchByEmailAsync(dto.Email);
    if (user is null || !_password.Verify(user, dto.Password))
      return null;

    return _tokens.Generate(user.Id, user.Email, user.Role);
  }
}
