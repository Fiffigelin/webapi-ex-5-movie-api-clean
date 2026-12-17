using System;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IUserProfileRepository
{
  Task<UserProfile?> FetchByEmailAsync(string email);
  Task<UserProfile?> FetchByIdAsync(Guid userId);
}
