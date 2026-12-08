using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Core.DomainContracts;

public interface IGenreRepository
{
  Task<PagedResult<Genre>> FetchAsync(PagingParameters paging);
  Task<Genre?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<PagedResult<Genre>> FetchByMovieIdAsync(Guid movieId, PagingParameters paging);
  Task<IEnumerable<MovieGenre>> FetchGenresByMovieAsync(Guid id);
  Task<bool> ExistsAsync(Guid id);
  Task<bool> NameExistsAsync(string name);
  Task<bool> MovieGenreExistsAsync(Guid movieId, Guid genreId);

  void Add(Genre genre);
  void Update(Genre genre);
  void Remove(Genre genre);
  void AddMovieGenre(MovieGenre movieGenre);
}