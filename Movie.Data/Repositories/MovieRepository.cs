using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class MovieRepository : IMovieRepository
{
  private readonly MovieDbContext _context;

  public MovieRepository(MovieDbContext context)
  {
    _context = context;
  }

  public async Task<bool> ExistsAsync(Guid id) =>
      await _context.Movies.AnyAsync(m => m.Id == id);
}