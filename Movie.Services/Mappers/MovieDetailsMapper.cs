using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Models;

namespace Movie.Services.Mappers;

public static class MovieDetailMapper
{
  public static MovieDetailsDto ToDto(MovieDetails movieDetails) => new()
  {
    Id = movieDetails.Id,
    Synopsis = movieDetails.Synopsis,
    Language = movieDetails.Language,
    Budget = movieDetails.Budget,
  };

  public static MovieDetails ToEntity(Guid movieId, CreateMovieDetailsDto movieDetails) => new()
  {
    Id = Guid.NewGuid(),
    Synopsis = movieDetails.Synopsis,
    Language = movieDetails.Language,
    Budget = movieDetails.Budget,
    MovieId = movieId
  };
}