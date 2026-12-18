using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DomainContracts.Auth;
using Movie.Core.DTOs.Auth;
using Movie.Core.Exceptions;

namespace Movie.Services;

public class AuthService : IAuthService
{
  private readonly IAuthUnitOfWork _unitOfWork;
  private readonly IPasswordVerifier _password;
  private readonly ITokenGenerator _tokens;

  public AuthService(IAuthUnitOfWork unitOfWork, IPasswordVerifier passwordVerifier, ITokenGenerator tokenGenerator)
  {
    _unitOfWork = unitOfWork;
    _password = passwordVerifier;
    _tokens = tokenGenerator;
  }
  public async Task<AdminProfileDto> GetProfileAsync(Guid userId)
  {
    var user = await _unitOfWork.AuthenticatedRepository
        .FetchByIdAsync(userId) ?? throw new NotFoundException("Could not find a user by that Id");

    return new AdminProfileDto
    {
      Id = user.Id,
      Name = user.Profile!.Name,
      Email = user.Email,
      Role = user.Role.Value
    };
  }

  public async Task<TokenDto?> LoginAsync(LoginDto dto)
  {
    var user = await _unitOfWork.AuthenticatedRepository.FetchByEmailAsync(dto.Email);
    if (user is null || !_password.Verify(user, dto.Password))
      return null;

    return _tokens.Generate(user.Id, user.Email, user.Role.Value);
  }
}
