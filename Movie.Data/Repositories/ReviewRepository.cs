using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
  private readonly MovieDbContext _context;

  public ReviewRepository(MovieDbContext context) => _context = context;

  public async Task<IEnumerable<Review>> FetchAsync() =>
    await _context.Reviews.AsNoTracking().ToListAsync();

  public async Task<Review?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Reviews : _context.Reviews.AsNoTracking();
    return await query.FirstOrDefaultAsync(r => r.Id == id);
  }

  public async Task<IEnumerable<Review>> FetchByMovieIdAsync(Guid movieId) =>
    await _context.Reviews
      .AsNoTracking()
      .Where(r => r.MovieId == movieId)
      .ToListAsync();

  public void Add(Review review) =>
    _context.Reviews.Add(review);
  public void Update(Review review) =>
    _context.Reviews.Update(review);
  public void Remove(Review review) =>
    _context.Reviews.Remove(review);
}