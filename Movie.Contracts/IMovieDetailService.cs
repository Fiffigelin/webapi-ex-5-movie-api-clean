using Movie.Core.DTOs.MovieDetail;

namespace Movie.Contracts;

public interface IMovieDetailService
{
  Task<IEnumerable<MovieDetailsDto>> GetMovieDetailsAsync();
  Task<MovieDetailsDto> GetMovieDetailAsync(Guid id);

  Task<MovieDetailsDto> CreateMovieDetailAsync(Guid id, CreateMovieDetailsDto dto);
  Task UpdateMovieDetailAsync(Guid id, UpdateMovieDetailsDto dto);
  Task DeleteMovieDetailAsync(Guid id);
}