using Movie.Core.DTOs.Genre;

namespace Movie.Contracts;

public interface IGenreService
{
  Task<IEnumerable<GenreDto>> GetGenresAsync();
  Task<GenreDto> GetGenreAsync(Guid id);
  Task<IEnumerable<GenreDto>> GetGenresByMovieAsync(Guid id);

  Task<GenreDto> CreateGenreAsync(CreateGenreDto dto);
  Task<GenreDto> AddToMovieAsync(Guid movieId, Guid genreId);
  Task UpdateGenreAsync(Guid id, UpdateGenreDto dto);
  Task DeleteGenreAsync(Guid id);
}