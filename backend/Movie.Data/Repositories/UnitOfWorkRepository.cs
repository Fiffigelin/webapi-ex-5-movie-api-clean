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
  private readonly IGenreRepository _genreRepository;
  private readonly IReviewRepository _reviewRepository;
  private readonly IUserProfileRepository _userProfileRepository;

  public UnitOfWork(
    MovieDbContext context,
    IActorRepository actorRepository,
    IMovieRepository movieRepository,
    IMovieDetailsRepository movieDetailsRepository,
    IGenreRepository genreRepository,
    IReviewRepository reviewRepository,
        IUserProfileRepository userProfileRepository
  )
  {
    _context = context;
    _actorRepository = actorRepository;
    _movieRepository = movieRepository;
    _movieDetailsRepository = movieDetailsRepository;
    _genreRepository = genreRepository;
    _reviewRepository = reviewRepository;
    _userProfileRepository = userProfileRepository;
  }
  public IActorRepository ActorRepository => _actorRepository;

  public IMovieRepository MovieRepository => _movieRepository;

  public IMovieDetailsRepository MovieDetailsRepository => _movieDetailsRepository;

  public IGenreRepository GenreRepository => _genreRepository;

  public IReviewRepository ReviewRepository => _reviewRepository;

  public IUserProfileRepository UserProfileRepository => _userProfileRepository;

  public Task CompleteAsync() => _context.SaveChangesAsync();
}