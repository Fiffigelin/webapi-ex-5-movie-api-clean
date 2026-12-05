using Movie.Core.DTOs.Actor;

namespace Movie.Contracts;

public interface IActorService
{
  Task<IEnumerable<ActorDto>> GetActorsAsync();
  Task<ActorDto> GetActorAsync(Guid id);
  Task<ActorDto> CreateActorAsync(CreateActorDto dto);
  Task UpdateActorAsync(Guid id, UpdateActorDto dto);
  Task DeleteActorAsync(Guid id);
  Task<IEnumerable<MovieActorDto>> GetActorsByMovieAsync(Guid movieId);
  Task<MovieActorDto?> GetMovieActorAsync(Guid id);
  Task<MovieActorDto> AddActorToMovieAsync(Guid movieId, Guid actorId, CreateMovieActorDto dto);
}