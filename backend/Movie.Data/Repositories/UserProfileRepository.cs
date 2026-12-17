using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
  private readonly MovieDbContext _context;

  public UserProfileRepository(MovieDbContext context)
  {
    _context = context;
  }

  public Task<UserProfile?> FetchByEmailAsync(string email) =>
    _context.UserProfiles.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

  public Task<UserProfile?> FetchByIdAsync(Guid userId) =>
    _context.UserProfiles.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
}
