using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Actor;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.DTOs.Review;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Core.ViewModels;
using Movie.Data.Context;
using Movie.Data.Extensions;

namespace Movie.Data.Repositories;

public class MovieRepository : IMovieRepository
{
  private readonly MovieDbContext _context;

  public MovieRepository(MovieDbContext context) => _context = context;

  public async Task<PagedResult<MovieModel>> FetchAsync(
    string? genre, int? year, string? actor, PagingParameters paging)
  {
    var query = _context.Movies.AsNoTracking().AsQueryable();

    if (!string.IsNullOrWhiteSpace(genre))
      query = query.Where(m => m.MovieGenres.Any(mg => mg.Genre.Name == genre));

    if (year.HasValue)
      query = query.Where(m => m.Year == year.Value);

    if (!string.IsNullOrWhiteSpace(actor))
      query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name.Contains(actor)));

    return await query
      .OrderBy(m => m.Title).ThenBy(m => m.Id)
      .ToPagedResultAsync(paging);
  }

  public async Task<MovieModel?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Movies : _context.Movies.AsNoTracking();
    return await query.FirstOrDefaultAsync(m => m.Id == id);
  }

  public async Task<MovieDetails?> FetchMovieDetailsByMovieIdAsync(Guid movieId) =>
    await _context.MovieDetails
      .AsNoTracking()
      .FirstOrDefaultAsync(md => md.MovieId == movieId);

  public async Task<MovieModel?> FetchMovieWithDetailsAsync(Guid id) =>
    await _context.Movies.Include(m => m.MovieDetails).FirstOrDefaultAsync(m => m.Id == id);

  public async Task<PagedResult<MovieViewModel>> FetchViewModelsAsync(PagingParameters paging) =>
    await ViewModelQuery().ToPagedResultAsync(paging);

  public async Task<MovieViewModel?> FetchViewModelByIdAsync(Guid id) =>
    await ViewModelQuery().FirstOrDefaultAsync(vm => vm.Id == id);

  public async Task<bool> ExistsAsync(Guid id) =>
      await _context.Movies.AnyAsync(m => m.Id == id);

  public async Task<bool> DetailExistsByMovie(Guid id) =>
    await _context.MovieDetails.AnyAsync(md => md.MovieId == id);

  public async Task<bool> IsTitleUnique(string title) =>
    !await _context.Movies.AnyAsync(m => m.Title == title);

  public void Add(MovieModel movie) => _context.Movies.Add(movie);
  public void Update(MovieModel movie) => _context.Movies.Update(movie);
  public void Remove(MovieModel movie) => _context.Movies.Remove(movie);

  private IQueryable<MovieViewModel> ViewModelQuery()
  {
    return _context.Movies
      .AsNoTracking()
      .AsSplitQuery()
      .Where(m => m.MovieDetails != null)
      .Where(m => m.MovieActors.Any())
      .OrderBy(m => m.Title).ThenBy(m => m.Id)
      .Select(m => new MovieViewModel
      {
        Id = m.Id,
        Title = m.Title,
        Year = m.Year,
        Duration = m.Duration,
        Details = new MovieDetailsDto
        {
          Synopsis = m.MovieDetails!.Synopsis,
          Language = m.MovieDetails.Language,
          Budget = m.MovieDetails.Budget
        },
        Genres = m.MovieGenres.Select(mg => mg.Genre.Name).ToList(),
        Actors = m.MovieActors.Select(ma => new MovieActorDto
        {
          Id = ma.Id,
          Name = ma.Actor.Name,
          BirthYear = ma.Actor.BirthYear,
          Role = ma.Role
        }).ToList(),
        Reviews = m.Reviews
    .OrderByDescending(r => r.CreatedAt)
    .Take(10)
    .Select(r => new ReviewDto
    {
      Id = r.Id,
      ReviewerName = r.ReviewerName,
      Comment = r.Comment,
      Rating = r.Rating,
      CreatedAt = r.CreatedAt
    })
    .ToList()
      });
  }
}