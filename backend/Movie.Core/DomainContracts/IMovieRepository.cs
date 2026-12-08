using System;
using System.Threading.Tasks;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Core.ViewModels;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
  Task<PagedResult<MovieModel>> FetchAsync(string? genre, int? year, string? actor, PagingParameters paging);
  Task<MovieModel?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<MovieDetails?> FetchMovieDetailsByMovieIdAsync(Guid movieId);
  Task<MovieModel?> FetchMovieWithDetailsAsync(Guid movieId);
  Task<PagedResult<MovieViewModel>> FetchViewModelsAsync(PagingParameters paging);
  Task<MovieViewModel?> FetchViewModelByIdAsync(Guid id);
  Task<bool> ExistsAsync(Guid id);
  Task<bool> DetailExistsByMovie(Guid id);
  Task<bool> IsTitleUnique(string title);

  void Add(MovieModel movie);
  void Update(MovieModel movie);
  void Remove(MovieModel movie);
}