namespace Movie.Contracts;

public interface IServiceManager
{
  IAuthService AuthService { get; }
  IActorService ActorService { get; }
  IMovieService MovieService { get; }
  IMovieDetailService MovieDetailService { get; }
  IGenreService GenreService { get; }
  IReviewService ReviewService { get; }
}