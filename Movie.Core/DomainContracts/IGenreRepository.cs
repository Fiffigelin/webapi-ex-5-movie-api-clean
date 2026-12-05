using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IGenreRepository
{
  Task<IEnumerable<Genre>> FetchAsync();
  Task<Genre?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<IEnumerable<Genre>> FetchByMovieIdAsync(Guid movieId);
  Task<bool> ExistsAsync(Guid id);
  Task<bool> NameExistsAsync(string name);
  Task<bool> MovieGenreExistsAsync(Guid movieId, Guid genreId);

  void Add(Genre genre);
  void Update(Genre genre);
  void Remove(Genre genre);
  void AddMovieGenre(MovieGenre movieGenre);
}