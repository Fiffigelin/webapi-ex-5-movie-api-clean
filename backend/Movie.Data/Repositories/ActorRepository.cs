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

public class ActorRepository : IActorRepository
{
  private readonly MovieDbContext _context;

  public ActorRepository(MovieDbContext context) => _context = context;

  public async Task<PagedResult<Actor>> FetchAsync(PagingParameters paging)
  {
    var query = _context.Actors.AsNoTracking();

    return await query
    .OrderBy(m => m.Name).ThenBy(m => m.Id)
    .ToPagedResultAsync(paging);
  }

  public async Task<Actor?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Actors : _context.Actors.AsNoTracking();
    return await query.FirstOrDefaultAsync(a => a.Id == id);
  }

  public async Task<bool> ExistsAsync(Guid id) =>
      await _context.Actors.AnyAsync(a => a.Id == id);

  public async Task<IEnumerable<MovieActor>> FetchMovieActorsByMovieAsync(Guid movieId)
  {
    var query = _context.MovieActors
      .AsNoTracking()
      .Include(ma => ma.Actor)
      .Where(ma => ma.MovieId == movieId);

    return await query
      .OrderBy(m => m.Role).ThenBy(m => m.Id)
      .ToListAsync();
  }

  public async Task<MovieActor?> FetchMovieActorByIdAsync(Guid id) =>
    await _context.MovieActors
      .AsNoTracking()
      .Include(ma => ma.Actor)
      .FirstOrDefaultAsync(ma => ma.Id == id);

  public async Task<bool> MovieActorExistsAsync(Guid movieId, Guid actorId) =>
    await _context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);

  public async Task<bool> Has10OrMoreActorsAsync(Guid movieId) =>
    await _context.MovieActors.CountAsync(ma => ma.MovieId == movieId) >= 10;

  public void Add(Actor actor) => _context.Actors.Add(actor);
  public void Update(Actor actor) => _context.Actors.Update(actor);
  public void Remove(Actor actor) => _context.Actors.Remove(actor);
  public void AddMovieActor(MovieActor movieActor) => _context.MovieActors.Add(movieActor);
}