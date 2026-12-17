using System;
using Movie.Core.DTOs.Auth;

namespace Movie.Core.DomainContracts;

public interface ITokenGenerator
{
  TokenDto Generate(Guid userId, string email, string role);
}