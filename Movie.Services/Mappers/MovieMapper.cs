using Movie.Core.DTOs.Movie;
using Movie.Core.Models;

namespace Movie.Services.Mappers;

public static class MovieMapper
{
  public static MovieDto ToDto(MovieModel movie) => new()
  {
    Id = movie.Id,
    Title = movie.Title,
    Year = movie.Year,
    Duration = movie.Duration
  };

  public static MovieModel ToEntity(CreateMovieDto dto) => new()
  {
    Id = Guid.NewGuid(),
    Title = dto.Title,
    Year = dto.Year,
    Duration = dto.Duration
  };
}