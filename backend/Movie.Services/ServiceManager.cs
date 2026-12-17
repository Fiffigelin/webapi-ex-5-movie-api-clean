using Movie.Contracts;

namespace Movie.Services;

public class ServiceManager : IServiceManager
{
  public IActorService ActorService { get; }
  public IMovieService MovieService { get; }
  public IMovieDetailService MovieDetailService { get; }
  public IGenreService GenreService { get; }
  public IReviewService ReviewService { get; }
  public IAuthService AuthService { get; }

  public ServiceManager(
    IActorService actorService,
    IMovieService movieService,
    IMovieDetailService movieDetailService,
    IGenreService genreService,
    IReviewService reviewService,
    IAuthService authService
  )
  {
    ActorService = actorService;
    MovieService = movieService;
    MovieDetailService = movieDetailService;
    GenreService = genreService;
    ReviewService = reviewService;
    AuthService = authService;
  }
}