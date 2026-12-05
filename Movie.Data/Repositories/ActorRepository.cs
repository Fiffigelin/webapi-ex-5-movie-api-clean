using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Movie.Data.Context;

namespace Movie.Data.Repositories;

public class ActorRepository : IActorRepository
{
  private readonly MovieDbContext _context;

  public ActorRepository(MovieDbContext context) => _context = context;

  public async Task<IEnumerable<Actor>> FetchAsync() =>
    await _context.Actors.AsNoTracking().ToListAsync();

  public async Task<Actor?> FetchByIdAsync(Guid id, bool trackChanges = false)
  {
    var query = trackChanges ? _context.Actors : _context.Actors.AsNoTracking();
    return await query.FirstOrDefaultAsync(a => a.Id == id);
  }

  public async Task<bool> ExistsAsync(Guid id) =>
      await _context.Actors.AnyAsync(a => a.Id == id);

  public async Task<IEnumerable<MovieActor>> FetchMovieActorsByMovieAsync(Guid movieId) =>
      await _context.MovieActors
          .AsNoTracking()
          .Include(ma => ma.Actor)
          .Where(ma => ma.MovieId == movieId)
          .ToListAsync();

  public async Task<MovieActor?> FetchMovieActorByIdAsync(Guid id) =>
      await _context.MovieActors
          .AsNoTracking()
          .Include(ma => ma.Actor)
          .FirstOrDefaultAsync(ma => ma.Id == id);

  public async Task<bool> MovieActorExistsAsync(Guid movieId, Guid actorId) =>
      await _context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);

  public void Add(Actor actor) => _context.Actors.Add(actor);
  public void Update(Actor actor) => _context.Actors.Update(actor);
  public void Remove(Actor actor) => _context.Actors.Remove(actor);
  public void AddMovieActor(MovieActor movieActor) => _context.MovieActors.Add(movieActor);
}