using Movie.Core.DTOs.Actor;
using Movie.Core.Paging;

namespace Movie.Contracts;

public interface IActorService
{
  Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
  Task<ActorDto> GetActorAsync(Guid id);
  Task<ActorDto> CreateActorAsync(CreateActorDto dto);
  Task UpdateActorAsync(Guid id, UpdateActorDto dto);
  Task DeleteActorAsync(Guid id);
  Task<PagedResult<MovieActorDto>> GetActorsByMovieAsync(Guid movieId, PagingParameters paging);
  Task<MovieActorDto?> GetMovieActorAsync(Guid id);
  Task<MovieActorDto> AddActorToMovieAsync(Guid movieId, Guid actorId, CreateMovieActorDto dto);
}