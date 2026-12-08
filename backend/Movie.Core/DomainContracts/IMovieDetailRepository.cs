using System;
using System.Threading.Tasks;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Core.DomainContracts;

public interface IMovieDetailsRepository
{
  Task<PagedResult<MovieDetails>> FetchAsync(PagingParameters paging);
  Task<MovieDetails?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<MovieDetails?> FetchByMovieIdAsync(Guid movieId);
  Task<bool> ExistsForMovieAsync(Guid movieId);

  void Add(MovieDetails movieDetails);
  void Update(MovieDetails movieDetails);
  void Remove(MovieDetails movieDetails);
}