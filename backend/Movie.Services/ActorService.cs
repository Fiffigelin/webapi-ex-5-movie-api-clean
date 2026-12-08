using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Actor;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Services.Mappers;

namespace Movie.Services;

public class ActorService : IActorService
{
  private readonly IUnitOfWork _unitOfWork;

  public ActorService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

  public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
  {
    var actors = await _unitOfWork.ActorRepository.FetchAsync(paging);

    return actors.Map(a => ActorMapper.ToDto(a));
  }

  public async Task<ActorDto> GetActorAsync(Guid id)
  {
    var actor = await GetActorOrThrowAsync(id);

    return ActorMapper.ToDto(actor);
  }

  public async Task<ActorDto> CreateActorAsync(CreateActorDto dto)
  {
    ValidateBirthYear(dto.BirthYear);

    var actor = ActorMapper.ToEntity(dto);

    _unitOfWork.ActorRepository.Add(actor);
    await _unitOfWork.CompleteAsync();

    return ActorMapper.ToDto(actor);
  }

  public async Task UpdateActorAsync(Guid id, UpdateActorDto dto)
  {
    ValidateBirthYear(dto.BirthYear);

    var actor = await GetActorOrThrowAsync(id, trackChanges: true);

    actor.Name = dto.Name;
    actor.BirthYear = dto.BirthYear;

    _unitOfWork.ActorRepository.Update(actor);
    await _unitOfWork.CompleteAsync();
  }

  public async Task DeleteActorAsync(Guid id)
  {
    var actor = await GetActorOrThrowAsync(id, trackChanges: true);

    _unitOfWork.ActorRepository.Remove(actor);
    await _unitOfWork.CompleteAsync();
  }

  public async Task<IEnumerable<MovieActorDto>> GetActorsByMovieAsync(Guid movieId)
  {
    if (!await _unitOfWork.MovieRepository.ExistsAsync(movieId))
    {
      throw new NotFoundException($"Movie with id {movieId} was not found.");
    }

    var data = await _unitOfWork.ActorRepository.FetchMovieActorsByMovieAsync(movieId);

    return [.. data.Select(ActorMapper.ToMovieActorDto)];
  }

  public async Task<MovieActorDto?> GetMovieActorAsync(Guid id)
  {
    var data = await _unitOfWork.ActorRepository.FetchMovieActorByIdAsync(id);
    return data is null ? throw new NotFoundException($"MovieActor with id {id} was not found") : ActorMapper.ToMovieActorDto(data);
  }

  public async Task<MovieActorDto> AddActorToMovieAsync(Guid movieId, Guid actorId, CreateMovieActorDto dto)
  {
    var actor = await GetActorOrThrowAsync(actorId);

    if (!await _unitOfWork.MovieRepository.ExistsAsync(movieId))
      throw new NotFoundException("Movie not found.");

    if (await _unitOfWork.ActorRepository.MovieActorExistsAsync(movieId, actor.Id))
      throw new ConflictException("This actor is already connected to the movie.");

    var genres = await GetGenresToMovie(movieId);
    if (genres.Any(g => g.Genre.Name == "Documentary") && await MovieHasMoreThan10Actors(movieId))
    {
      throw new BadRequestException($"Documentary movie with id {movieId} cannot have more than 10 actors.");
    }

    var movieActor = ActorMapper.ToMovieActorEntity(movieId, actor.Id, dto);

    _unitOfWork.ActorRepository.AddMovieActor(movieActor);
    await _unitOfWork.CompleteAsync();

    var result = ActorMapper.ToMovieActorDtoWithActor(movieActor, actor);

    return result;
  }

  private async Task<Actor> GetActorOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _unitOfWork.ActorRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Actor with id {id} was not found.");
  }

  private static void ValidateBirthYear(int? birthYear)
  {
    if (birthYear > DateTime.UtcNow.Year)
    {
      throw new BadRequestException("Birth year cannot be in the future");
    }
  }

  private async Task<IEnumerable<MovieGenre>> GetGenresToMovie(Guid id)
  {
    return await _unitOfWork.GenreRepository.FetchGenresByMovieAsync(id);
  }

  private async Task<bool> MovieHasMoreThan10Actors(Guid id)
  {
    return await _unitOfWork.ActorRepository.Has10OrMoreActorsAsync(id);
  }
}