using Movie.Contracts;

public class ServiceManager : IServiceManager
{
  public IActorService ActorService { get; }
  public IMovieService MovieService { get; }
  public IMovieDetailService MovieDetailService { get; }

  public ServiceManager(
    IActorService actorService,
    IMovieService movieService,
    IMovieDetailService movieDetailService
  )
  {
    ActorService = actorService;
    MovieService = movieService;
    MovieDetailService = movieDetailService;
  }
}