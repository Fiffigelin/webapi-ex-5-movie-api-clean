using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Services.Mappers;

namespace Movie.Services;

public class MovieDetailService : IMovieDetailService
{
  private readonly IUnitOfWork _unitOfWork;

  public MovieDetailService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

  public async Task<PagedResult<MovieDetailsDto>> GetMovieDetailsAsync(PagingParameters paging)
  {
    var details = await _unitOfWork.MovieDetailsRepository.FetchAsync(paging);

    return details.Map(d => MovieDetailMapper.ToDto(d));
  }

  public async Task<MovieDetailsDto> GetMovieDetailAsync(Guid id)
  {
    var detail = await GetDetailOrThrowAsync(id);

    return MovieDetailMapper.ToDto(detail);
  }

  public async Task<MovieDetailsDto> CreateMovieDetailAsync(Guid id, CreateMovieDetailsDto dto)
  {
    NegativeBudgetCheck(dto.Budget);
    var genres = await GetGenresToMovie(id);

    if (genres.Any() && genres.Any(g => g.Genre.Name == "Documentary") && dto.Budget > 1000000)
    {
      throw new BadRequestException(
          "Movie with genre 'Documentary' cannot have a budget over 1 million.");
    }

    if (await DoesMovieExist(id) == false)
    {
      throw new NotFoundException($"Movie with id {id} was not found.");
    }

    if (await DoesDetailsExist(id) == true)
    {
      throw new ConflictException($"Movie with id {id} already have details.");
    }

    var detail = MovieDetailMapper.ToEntity(id, dto);

    _unitOfWork.MovieDetailsRepository.Add(detail);
    await _unitOfWork.CompleteAsync();

    return MovieDetailMapper.ToDto(detail);
  }

  public async Task UpdateMovieDetailAsync(Guid id, UpdateMovieDetailsDto dto)
  {
    NegativeBudgetCheck(dto.Budget);
    var genres = await GetGenresToMovie(id);

    if (genres.Any(g => g.Genre.Name == "Documentary") && dto.Budget > 1000000)
    {
      throw new BadRequestException(
          "Movie with genre 'Documentary' cannot have a budget over 1 million.");
    }

    var detail = await GetDetailOrThrowAsync(id, trackChanges: true);

    detail.Synopsis = dto.Synopsis;
    detail.Language = dto.Language;
    detail.Budget = dto.Budget;

    _unitOfWork.MovieDetailsRepository.Update(detail);
    await _unitOfWork.CompleteAsync();
  }

  public async Task DeleteMovieDetailAsync(Guid id)
  {
    var detail = await GetDetailOrThrowAsync(id, trackChanges: true);

    _unitOfWork.MovieDetailsRepository.Remove(detail);
    await _unitOfWork.CompleteAsync();
  }

  private async Task<MovieDetails> GetDetailOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _unitOfWork.MovieDetailsRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Movie details with id {id} was not found.");
  }

  private async Task<bool> DoesMovieExist(Guid id)
  {
    return await _unitOfWork.MovieRepository.ExistsAsync(id);
  }

  private async Task<bool> DoesDetailsExist(Guid id)
  {
    return await _unitOfWork.MovieRepository.DetailExistsByMovie(id);
  }

  private void NegativeBudgetCheck(int? budget)
  {
    if (budget < 0)
    {
      throw new BadRequestException("Budget must be in positive figures.");
    }
  }

  private async Task<IEnumerable<MovieGenre>> GetGenresToMovie(Guid id)
  {
    return await _unitOfWork.GenreRepository.FetchGenresByMovieAsync(id);
  }
}