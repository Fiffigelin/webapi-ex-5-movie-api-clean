using Movie.Contracts;

public class ServiceManager : IServiceManager
{
  public IActorService ActorService { get; }

  public IMovieService MovieService { get; }

  public ServiceManager(
    IActorService actorService,
    IMovieService movieService
  )
  {
    ActorService = actorService;
    MovieService = movieService;
  }
}