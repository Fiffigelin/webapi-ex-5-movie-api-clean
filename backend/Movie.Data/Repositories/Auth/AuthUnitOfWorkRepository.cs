using System.Threading.Tasks;
using Movie.Core.DomainContracts.Auth;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class AuthUnitOfWork : IAuthUnitOfWork
{
  private readonly AuthDbContext _context;
  private readonly IAuthenticatedRepository _authenticatedRepository;

  public AuthUnitOfWork(
    AuthDbContext context,
    IAuthenticatedRepository authenticatedRepository
  )
  {
    _context = context;
    _authenticatedRepository = authenticatedRepository;
  }

  public IAuthenticatedRepository AuthenticatedRepository => _authenticatedRepository;

  public Task CompleteAsync() => _context.SaveChangesAsync();
}