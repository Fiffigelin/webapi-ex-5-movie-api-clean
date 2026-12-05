using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class GenreRepository : IGenreRepository
{
  private readonly MovieDbContext _context;

  public GenreRepository(MovieDbContext context) => _context = context;

  public void Add(Genre genre) =>
    _context.Genre.Add(genre);

  public void AddMovieGenre(MovieGenre movieGenre)
  {
    _context.MovieGenre.Add(movieGenre);
  }

  public async Task<bool> ExistsAsync(Guid id) =>
    await _context.Genre.AnyAsync(g => g.Id == id);


  public async Task<IEnumerable<Genre>> FetchAsync() =>
    await _context.Genre.AsNoTracking().ToListAsync();

  public async Task<Genre?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Genre : _context.Genre.AsNoTracking();
    return await query.FirstOrDefaultAsync(g => g.Id == id);
  }

  public async Task<IEnumerable<Genre>> FetchByMovieIdAsync(Guid movieId)
  {
    return await _context.MovieGenre
      .AsNoTracking()
      .Include(mg => mg.Genre)
      .Where(mg => mg.MovieId == movieId)
      .Select(mg => mg.Genre)
      .ToListAsync();
  }

  public async Task<bool> MovieGenreExistsAsync(Guid movieId, Guid genreId)
  {
    return await _context.MovieGenre.AnyAsync(mg => mg.MovieId == movieId && mg.GenreId == genreId);
  }

  public async Task<bool> NameExistsAsync(string name)
  {
    return await _context.Genre.AnyAsync(g => g.Name == name);
  }

  public void Remove(Genre genre) =>
    _context.Genre.Remove(genre);

  public void Update(Genre genre) =>
    _context.Genre.Update(genre);
}