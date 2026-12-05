using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class MovieDetailRepository : IMovieDetailsRepository
{
  private readonly MovieDbContext _context;

  public MovieDetailRepository(MovieDbContext context) => _context = context;


  public async Task<bool> ExistsForMovieAsync(Guid movieId) =>
    await _context.MovieDetails.AnyAsync(md => md.MovieId == movieId);

  public async Task<IEnumerable<MovieDetails>> FetchAsync() =>
    await _context.MovieDetails.AsNoTracking().ToListAsync();

  public async Task<MovieDetails?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.MovieDetails : _context.MovieDetails.AsNoTracking();
    return await query.FirstOrDefaultAsync(md => md.Id == id);
  }

  public async Task<MovieDetails?> FetchByMovieIdAsync(Guid movieId) => await _context.MovieDetails
      .AsNoTracking()
      .FirstOrDefaultAsync(md => md.MovieId == movieId);

  public void Add(MovieDetails movieDetails)
  {
    _context.MovieDetails.Add(movieDetails);
  }
  public void Update(MovieDetails movieDetails)
  {
    _context.MovieDetails.Update(movieDetails);
  }
  public void Remove(MovieDetails movieDetails)
  {
    _context.MovieDetails.Remove(movieDetails);
  }
}