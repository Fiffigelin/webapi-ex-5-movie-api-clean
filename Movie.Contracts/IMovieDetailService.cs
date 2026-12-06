using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Paging;

namespace Movie.Contracts;

public interface IMovieDetailService
{
  Task<PagedResult<MovieDetailsDto>> GetMovieDetailsAsync(PagingParameters paging);
  Task<MovieDetailsDto> GetMovieDetailAsync(Guid id);

  Task<MovieDetailsDto> CreateMovieDetailAsync(Guid id, CreateMovieDetailsDto dto);
  Task UpdateMovieDetailAsync(Guid id, UpdateMovieDetailsDto dto);
  Task DeleteMovieDetailAsync(Guid id);
}