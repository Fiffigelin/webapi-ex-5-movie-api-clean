
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Paging;
using Movie.Core.ViewModels;

namespace Movie.Contracts;

public interface IMovieService
{
  Task<PagedResult<MovieDto>> GetFiltreredMoviesAsync(
    string? genre, int? year, string? actor, PagingParameters paging);
  Task<MovieDto> GetMovieAsync(Guid id);
  Task<MovieDto> CreateMovieAsync(CreateMovieDto dto);

  Task UpdateMovieAsync(Guid id, UpdateMovieDto dto);
  Task PatchMovieWithDetailAsync(
    Guid movieId,
    JsonPatchDocument<MoviePatchDto> patchDocument);
  Task DeleteMovieAsync(Guid id);

  Task<MovieDetailsDto> GetMovieDetailByMovie(Guid id);
  Task<PagedResult<MovieViewModel>> GetViewModelsAsync(PagingParameters paging);
  Task<MovieViewModel> GetViewModelAsync(Guid id);
}
