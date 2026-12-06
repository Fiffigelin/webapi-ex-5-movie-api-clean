using System;
using System.Threading.Tasks;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
  Task<PagedResult<Review>> FetchAsync(PagingParameters paging);
  Task<Review?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<PagedResult<Review>> FetchByMovieIdAsync(Guid movieId, PagingParameters paging);

  void Add(Review review);
  void Update(Review review);
  void Remove(Review review);
}