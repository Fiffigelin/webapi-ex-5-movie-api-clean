
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.ViewModels;

namespace Movie.Contracts;

public interface IMovieService
{
  Task<IEnumerable<MovieDto>> GetFiltreredMoviesAsync(string? genre, int? year, string? actor);
  Task<MovieDto> GetMovieAsync(Guid id);
  Task<MovieDto> CreateMovieAsync(CreateMovieDto dto);
  Task UpdateMovieAsync(Guid id, UpdateMovieDto dto);
  Task DeleteMovieAsync(Guid id);
  Task<MovieDetailsDto> GetMovieDetailByMovie(Guid id);
  Task<IEnumerable<MovieViewModel>> GetViewModelsAsync();
  Task<MovieViewModel> GetViewModelAsync(Guid id);
}
