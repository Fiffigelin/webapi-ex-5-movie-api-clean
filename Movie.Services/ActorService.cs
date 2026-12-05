using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Actor;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Services.Mappers;

namespace Movie.Services;

public class ActorService : IActorService
{
  private readonly IUnitOfWork _uniteOfWork;

  public ActorService(IUnitOfWork uniteOfWork) => _uniteOfWork = uniteOfWork;

  public async Task<IEnumerable<ActorDto>> GetActorsAsync()
  {
    var actors = await _uniteOfWork.ActorRepository.FetchAsync();

    return [.. actors.Select(ActorMapper.ToDto)];
  }

  public async Task<ActorDto> GetActorAsync(Guid id)
  {
    var actor = await GetActorOrThrowAsync(id, trackChanges: true);

    return ActorMapper.ToDto(actor);
  }

  public async Task<ActorDto> CreateActorAsync(CreateActorDto dto)
  {
    ValidateBirthYear(dto.BirthYear);

    var actor = ActorMapper.ToEntity(dto);

    _uniteOfWork.ActorRepository.Add(actor);
    await _uniteOfWork.CompleteAsync();

    return ActorMapper.ToDto(actor);
  }

  public async Task UpdateActorAsync(Guid id, UpdateActorDto dto)
  {
    ValidateBirthYear(dto.BirthYear);

    var actor = await GetActorOrThrowAsync(id, trackChanges: true);

    actor.Name = dto.Name;
    actor.BirthYear = dto.BirthYear;

    _uniteOfWork.ActorRepository.Update(actor);
    await _uniteOfWork.CompleteAsync();
  }

  public async Task DeleteActorAsync(Guid id)
  {
    var actor = await GetActorOrThrowAsync(id, trackChanges: true);

    _uniteOfWork.ActorRepository.Remove(actor);
    await _uniteOfWork.CompleteAsync();
  }

  public async Task<IEnumerable<MovieActorDto>> GetActorsByMovieAsync(Guid movieId)
  {
    var data = await _uniteOfWork.ActorRepository.FetchMovieActorsByMovieAsync(movieId);

    return [.. data.Select(ActorMapper.ToMovieActorDto)];
  }

  public async Task<MovieActorDto?> GetMovieActorAsync(Guid id)
  {
    var data = await _uniteOfWork.ActorRepository.FetchMovieActorByIdAsync(id);
    return data is null ? throw new NotFoundException($"MovieActor with id {id} was not found") : ActorMapper.ToMovieActorDto(data);
  }

  public async Task<MovieActorDto> AddActorToMovieAsync(Guid movieId, Guid actorId, CreateMovieActorDto dto)
  {
    var actor = await GetActorOrThrowAsync(actorId);

    if (!await _uniteOfWork.MovieRepository.ExistsAsync(movieId))
      throw new NotFoundException("Movie not found.");

    if (await _uniteOfWork.ActorRepository.MovieActorExistsAsync(movieId, actor.Id))
      throw new ConflictException("This actor is already connected to the movie.");

    var movieActor = ActorMapper.ToMovieActorEntity(movieId, actor.Id, dto);

    _uniteOfWork.ActorRepository.AddMovieActor(movieActor);
    await _uniteOfWork.CompleteAsync();

    var result = ActorMapper.ToMovieActorDtoWithActor(movieActor, actor);

    return result;
  }

  private async Task<Actor> GetActorOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _uniteOfWork.ActorRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Actor with id {id} was not found.");
  }

  private static void ValidateBirthYear(int? birthYear)
  {
    if (birthYear > DateTime.UtcNow.Year)
    {
      throw new BadRequestException("Birth year cannot be in the future");
    }
  }
}