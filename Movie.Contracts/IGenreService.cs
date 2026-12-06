using Movie.Core.DTOs.Genre;
using Movie.Core.Paging;

namespace Movie.Contracts;

public interface IGenreService
{
  Task<PagedResult<GenreDto>> GetGenresAsync(PagingParameters paging);
  Task<GenreDto> GetGenreAsync(Guid id);
  Task<PagedResult<GenreDto>> GetGenresByMovieAsync(Guid id, PagingParameters paging);

  Task<GenreDto> CreateGenreAsync(CreateGenreDto dto);
  Task<GenreDto> AddToMovieAsync(Guid movieId, Guid genreId);
  Task UpdateGenreAsync(Guid id, UpdateGenreDto dto);
  Task DeleteGenreAsync(Guid id);
}