using System;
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

  public async Task<MovieDetails?> FetchByMovieIdAsync(Guid movieId) => await _context.MovieDetails
      .AsNoTracking()
      .FirstOrDefaultAsync(md => md.MovieId == movieId);
}