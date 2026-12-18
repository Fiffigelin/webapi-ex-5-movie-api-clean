using System;
using System.Threading.Tasks;
using Movie.Core.Models.Auth;

namespace Movie.Core.DomainContracts.Auth;

public interface IAuthenticatedRepository
{
  Task<Authenticated?> FetchByEmailAsync(string email);
  Task<Authenticated?> FetchByIdAsync(Guid userId);
}
