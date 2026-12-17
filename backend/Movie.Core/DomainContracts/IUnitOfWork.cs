using System.Threading.Tasks;

namespace Movie.Core.DomainContracts;

public interface IUnitOfWork
{
  IActorRepository ActorRepository { get; }
  IMovieRepository MovieRepository { get; }
  IMovieDetailsRepository MovieDetailsRepository { get; }
  IGenreRepository GenreRepository { get; }
  IReviewRepository ReviewRepository { get; }
  IUserProfileRepository UserProfileRepository { get; }
  Task CompleteAsync();
}