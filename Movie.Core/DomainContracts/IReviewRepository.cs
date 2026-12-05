using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IReviewRepository
{
  Task<IEnumerable<Review>> FetchAsync();
  Task<Review?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<IEnumerable<Review>> FetchByMovieIdAsync(Guid movieId);

  void Add(Review review);
  void Update(Review review);
  void Remove(Review review);
}