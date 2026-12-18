using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts.Auth;
using Movie.Core.Models.Auth;
using Movie.Data.Context;

namespace Movie.Data.Repositories.Auth;

public class AuthenticatedRepository : IAuthenticatedRepository
{
  private readonly AuthDbContext _context;

  public AuthenticatedRepository(AuthDbContext context)
  {
    _context = context;
  }

  public async Task<Authenticated?> FetchByEmailAsync(string email) =>
    await _context.Authenticated
      .AsNoTracking()
      .Include(a => a.Role)
      .FirstOrDefaultAsync(u => u.Email == email);

  public async Task<Authenticated?> FetchByIdAsync(Guid userId) =>
    await _context.Authenticated
      .AsNoTracking()
      .Include(a => a.Role)
      .Include(a => a.Profile)
      .SingleOrDefaultAsync(a => a.Id == userId);
}
