using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Genre;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Services.Mappers;

namespace Movie.Services;

public class GenreService : IGenreService
{
  private readonly IUnitOfWork _unitOfWork;

  public GenreService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

  public async Task<PagedResult<GenreDto>> GetGenresAsync(PagingParameters paging)
  {
    var genres = await _unitOfWork.GenreRepository.FetchAsync(paging);

    return genres.Map(g => GenreMapper.ToDto(g));
  }

  public async Task<GenreDto> GetGenreAsync(Guid id)
  {
    var genre = await GetGenreOrThrowAsync(id);

    return GenreMapper.ToDto(genre);
  }

  public async Task<PagedResult<GenreDto>> GetGenresByMovieAsync(Guid id, PagingParameters paging)
  {
    if (await DoesMovieExist(id) == false)
    {
      throw new NotFoundException($"Movie with id {id} was not found.");
    }

    var genres = await _unitOfWork.GenreRepository.FetchByMovieIdAsync(id, paging);

    return genres.Map(g => GenreMapper.ToDto(g));
  }

  public async Task<GenreDto> CreateGenreAsync(CreateGenreDto dto)
  {
    if (await DoesNameExist(dto.Name) == true)
    {
      throw new ConflictException($"Genre with value {dto.Name} already exists.");
    }

    var genre = GenreMapper.ToEntity(dto.Name);

    _unitOfWork.GenreRepository.Add(genre);
    await _unitOfWork.CompleteAsync();

    return GenreMapper.ToDto(genre);
  }
  public async Task<GenreDto> AddToMovieAsync(Guid movieId, Guid genreId)
  {
    var genre = await GetGenreOrThrowAsync(genreId);

    if (await DoesMovieExist(movieId) == false)
    {
      throw new NotFoundException($"Movie with id {movieId} was not found.");
    }

    if (await DoesExistOnMovie(movieId, genreId) == true)
    {
      throw new ConflictException($"Genre with id {genreId} already exists on movie with id {movieId}.");
    }

    MovieGenre data = new()
    {
      MovieId = movieId,
      GenreId = genre.Id
    };

    _unitOfWork.GenreRepository.AddMovieGenre(data);
    await _unitOfWork.CompleteAsync();

    return GenreMapper.ToDto(genre);
  }

  public async Task UpdateGenreAsync(Guid id, UpdateGenreDto dto)
  {
    var genre = await GetGenreOrThrowAsync(id, trackChanges: true);

    var isRenamed = !string.Equals(genre.Name, dto.Name, StringComparison.OrdinalIgnoreCase);
    if (isRenamed && await DoesNameExist(dto.Name))
    {
      throw new ConflictException($"Genre with value {dto.Name} already exists.");
    }

    genre.Name = dto.Name;

    _unitOfWork.GenreRepository.Update(genre);
    await _unitOfWork.CompleteAsync();
  }

  public async Task DeleteGenreAsync(Guid id)
  {
    var genre = await GetGenreOrThrowAsync(id, trackChanges: true);

    _unitOfWork.GenreRepository.Remove(genre);
    await _unitOfWork.CompleteAsync();
  }

  private async Task<Genre> GetGenreOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _unitOfWork.GenreRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Genre with id {id} was not found.");
  }

  private async Task<bool> DoesMovieExist(Guid id)
  {
    return await _unitOfWork.MovieRepository.ExistsAsync(id);
  }

  private async Task<bool> DoesExistOnMovie(Guid movieId, Guid genreId)
  {
    return await _unitOfWork.GenreRepository.MovieGenreExistsAsync(movieId, genreId);
  }

  private async Task<bool> DoesNameExist(string name)
  {
    return await _unitOfWork.GenreRepository.NameExistsAsync(name);
  }
}