using Movie.Core.DTOs.Actor;
using Movie.Core.Models;

namespace Movie.Services.Mappers;

internal static class ActorMapper
{
  public static ActorDto ToDto(Actor actor) => new()
  {
    Id = actor.Id,
    Name = actor.Name,
    BirthYear = actor.BirthYear
  };

  public static Actor ToEntity(CreateActorDto dto) => new()
  {
    Id = Guid.NewGuid(),
    Name = dto.Name,
    BirthYear = dto.BirthYear
  };

  public static MovieActorDto ToMovieActorDto(MovieActor ma) => new()
  {
    Id = ma.Id,
    Name = ma.Actor.Name,
    BirthYear = ma.Actor.BirthYear,
    Role = ma.Role
  };

  public static MovieActorDto ToMovieActorDtoWithActor(MovieActor ma, Actor actor) => new()
  {
    Id = ma.Id,
    Name = actor.Name,
    BirthYear = actor.BirthYear,
    Role = ma.Role
  };

  public static MovieActor ToMovieActorEntity(Guid movieId, Guid actorId, CreateMovieActorDto dto) => new()
  {
    Id = Guid.NewGuid(),
    MovieId = movieId,
    ActorId = actorId,
    Role = dto.Role
  };
}