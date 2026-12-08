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

public class GenreRepository : IGenreRepository
{
  private readonly MovieDbContext _context;

  public GenreRepository(MovieDbContext context) => _context = context;


  public async Task<bool> ExistsAsync(Guid id) =>
    await _context.Genre.AnyAsync(g => g.Id == id);


  public async Task<PagedResult<Genre>> FetchAsync(PagingParameters paging)
  {
    var query = _context.Genre.AsNoTracking();

    return await query
      .OrderBy(g => g.Name)
      .ThenBy(g => g.Id)
      .ToPagedResultAsync(paging);
  }

  public async Task<Genre?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Genre : _context.Genre.AsNoTracking();
    return await query.FirstOrDefaultAsync(g => g.Id == id);
  }

  public async Task<PagedResult<Genre>> FetchByMovieIdAsync(Guid movieId, PagingParameters paging)
  {
    var query = _context.MovieGenre
      .AsNoTracking()
      .Include(mg => mg.Genre)
      .Where(mg => mg.MovieId == movieId)
      .Select(mg => mg.Genre);

    return await query
      .OrderBy(g => g.Name)
      .ThenBy(g => g.Id)
      .ToPagedResultAsync(paging);
  }

  public async Task<IEnumerable<MovieGenre>> FetchGenresByMovieAsync(Guid id) =>
    await _context.MovieGenre
      .AsNoTracking()
      .Include(mg => mg.Genre)
      .Where(mg => mg.MovieId == id)
      .ToListAsync();

  public async Task<bool> MovieGenreExistsAsync(Guid movieId, Guid genreId) =>
    await _context.MovieGenre.AnyAsync(mg => mg.MovieId == movieId && mg.GenreId == genreId);

  public async Task<bool> NameExistsAsync(string name) =>
    await _context.Genre.AnyAsync(g => g.Name == name);

  public void Add(Genre genre) =>
    _context.Genre.Add(genre);

  public void Remove(Genre genre) =>
    _context.Genre.Remove(genre);

  public void Update(Genre genre) =>
    _context.Genre.Update(genre);

  public void AddMovieGenre(MovieGenre movieGenre) =>
    _context.MovieGenre.Add(movieGenre);
}