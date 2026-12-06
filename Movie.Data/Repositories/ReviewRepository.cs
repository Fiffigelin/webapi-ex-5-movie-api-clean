using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Data.Context;
using Movie.Data.Extensions;

namespace Movie.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
  private readonly MovieDbContext _context;

  public ReviewRepository(MovieDbContext context) => _context = context;

  public async Task<PagedResult<Review>> FetchAsync(PagingParameters paging)
  {
    var query = _context.Reviews.AsNoTracking();

    return await query
      .OrderBy(r => r.MovieId)
      .ThenBy(r => r.Id)
      .ToPagedResultAsync(paging);
  }

  public async Task<Review?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Reviews : _context.Reviews.AsNoTracking();
    return await query.FirstOrDefaultAsync(r => r.Id == id);
  }

  public async Task<PagedResult<Review>> FetchByMovieIdAsync(Guid movieId, PagingParameters paging)
  {
    var query = _context.Reviews
      .AsNoTracking()
      .Where(r => r.MovieId == movieId);

    return await query
      .OrderBy(r => r.ReviewerName)
      .ThenBy(r => r.Id)
      .ToPagedResultAsync(paging);
  }

  public void Add(Review review) =>
    _context.Reviews.Add(review);
  public void Update(Review review) =>
    _context.Reviews.Update(review);
  public void Remove(Review review) =>
    _context.Reviews.Remove(review);
}