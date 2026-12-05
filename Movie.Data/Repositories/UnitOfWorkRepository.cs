using System.Threading.Tasks;
using Movie.Core.DomainContracts;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
  private readonly MovieDbContext _context;
  private readonly IActorRepository _actorRepository;
  private readonly IMovieRepository _movieRepository;

  private readonly IMovieDetailsRepository _movieDetailsRepository;

  public UnitOfWork(MovieDbContext context, IActorRepository actorRepository, IMovieRepository movieRepository, IMovieDetailsRepository movieDetailsRepository)
  {
    _context = context;
    _actorRepository = actorRepository;
    _movieRepository = movieRepository;
    _movieDetailsRepository = movieDetailsRepository;
  }
  public IActorRepository ActorRepository => _actorRepository;

  public IMovieRepository MovieRepository => _movieRepository;

  public IMovieDetailsRepository MovieDetailsRepository => _movieDetailsRepository;

  public Task CompleteAsync() => _context.SaveChangesAsync();
}