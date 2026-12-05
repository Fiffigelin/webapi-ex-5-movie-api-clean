using Movie.Contracts;

public class ServiceManager : IServiceManager
{
  public IActorService ActorService { get; }

  public ServiceManager(
    IActorService actorService
  )
  {
    ActorService = actorService;
  }
}