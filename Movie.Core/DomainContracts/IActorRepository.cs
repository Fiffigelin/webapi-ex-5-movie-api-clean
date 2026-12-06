using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IActorRepository
{
  Task<IEnumerable<Actor>> FetchAsync();
  Task<Actor?> FetchByIdAsync(Guid id, bool trackChanges = false);
  Task<bool> ExistsAsync(Guid id);

  Task<IEnumerable<MovieActor>> FetchMovieActorsByMovieAsync(Guid movieId);
  Task<MovieActor?> FetchMovieActorByIdAsync(Guid id);
  Task<bool> MovieActorExistsAsync(Guid movieId, Guid actorId);

  void Add(Actor actor);
  void Update(Actor actor);
  void Remove(Actor actor);
  void AddMovieActor(MovieActor movieActor);
}
