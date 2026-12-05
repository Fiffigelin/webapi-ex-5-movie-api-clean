using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IMovieDetailsRepository
{
  Task<IEnumerable<MovieDetails>> FetchAsync();
  Task<MovieDetails?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<MovieDetails?> FetchByMovieIdAsync(Guid movieId);
  Task<bool> ExistsForMovieAsync(Guid movieId);

  void Add(MovieDetails movieDetails);
  void Update(MovieDetails movieDetails);
  void Remove(MovieDetails movieDetails);
}