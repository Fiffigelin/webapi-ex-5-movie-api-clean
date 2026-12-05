using System.Threading.Tasks;

namespace Movie.Core.DomainContracts;

public interface IUnitOfWork
{
  IActorRepository ActorRepository { get; }
  IMovieRepository MovieRepository { get; }
  IMovieDetailsRepository MovieDetailsRepository { get; }
  Task CompleteAsync();
}