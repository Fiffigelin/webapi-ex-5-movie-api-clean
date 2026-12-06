namespace Movie.Contracts;

public interface IServiceManager
{
  IActorService ActorService { get; }
  IMovieService MovieService { get; }
  IMovieDetailService MovieDetailService { get; }
  IGenreService GenreService { get; }
  IReviewService ReviewService { get; }
}