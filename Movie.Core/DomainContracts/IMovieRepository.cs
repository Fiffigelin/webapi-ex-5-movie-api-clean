using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;
using Movie.Core.ViewModels;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
  Task<IEnumerable<MovieModel>> FetchAsync(string? genre, int? year, string? actor);
  Task<MovieModel?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<MovieDetails?> FetchMovieDetailsByMovieIdAsync(Guid movieId);
  Task<IEnumerable<MovieViewModel>> FetchViewModelsAsync();
  Task<MovieViewModel?> FetchViewModelByIdAsync(Guid id);
  Task<bool> ExistsAsync(Guid id);
  Task<bool> DetailExistsByMovie(Guid id);

  void Add(MovieModel movie);
  void Update(MovieModel movie);
  void Remove(MovieModel movie);
}