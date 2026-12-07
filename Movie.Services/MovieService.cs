using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Core.ViewModels;
using Movie.Services.Mappers;

namespace Movie.Services;

public class MovieService : IMovieService
{
  private readonly IUnitOfWork _unitOfWork;

  public MovieService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

  public async Task<PagedResult<MovieDto>> GetFiltreredMoviesAsync(
    string? genre, int? year, string? actor, PagingParameters paging)
  {
    var movies = await _unitOfWork.MovieRepository.FetchAsync(genre, year, actor, paging);

    return movies.Map(m => MovieMapper.ToDto(m));
  }

  public async Task<MovieDto> GetMovieAsync(Guid id)
  {
    var movie = await GetMovieOrThrowAsync(id);

    return MovieMapper.ToDto(movie);
  }

  public async Task<MovieDetailsDto> GetMovieDetailByMovie(Guid id)
  {
    if (await DoesMovieExist(id) == false)
    {
      throw new NotFoundException($"Movie with id {id} was not found.");
    }

    var movieDetail = await _unitOfWork.MovieRepository.FetchMovieDetailsByMovieIdAsync(id);

    if (movieDetail is null)
    {
      throw new NotFoundException($"Movie detail to movie with id {id} was not found.");
    }

    return MovieDetailMapper.ToDto(movieDetail);
  }

  public async Task<PagedResult<MovieViewModel>> GetViewModelsAsync(PagingParameters paging)
  {
    var viewModels = await _unitOfWork.MovieRepository.FetchViewModelsAsync(paging);

    foreach (var movie in viewModels.Items)
    {
      ApplyReviewLimit(movie);
    }

    return viewModels;
  }

  public async Task<MovieViewModel> GetViewModelAsync(Guid id)
  {
    var viewModel = await _unitOfWork.MovieRepository.FetchViewModelByIdAsync(id);

    if (viewModel is null)
    {
      throw new NotFoundException($"Movie data for movie with id {id} was not found.");
    }

    ApplyReviewLimit(viewModel);

    return viewModel;
  }

  public async Task<MovieDto> CreateMovieAsync(CreateMovieDto dto)
  {
    if (await IsMovieTitleUnique(dto.Title) == false)
    {
      throw new ConflictException($"A movie with the title {dto.Title} already exists.");
    }

    var movie = MovieMapper.ToEntity(dto);

    _unitOfWork.MovieRepository.Add(movie);
    await _unitOfWork.CompleteAsync();

    return MovieMapper.ToDto(movie);
  }
  public async Task UpdateMovieAsync(Guid id, UpdateMovieDto dto)
  {
    if (await IsMovieTitleUnique(dto.Title) == false)
    {
      throw new ConflictException($"A movie with the title {dto.Title} already exists.");
    }

    var movie = await GetMovieOrThrowAsync(id, trackChanges: true);

    movie.Title = dto.Title;
    movie.Year = dto.Year;
    movie.Duration = dto.Duration;

    _unitOfWork.MovieRepository.Update(movie);
    await _unitOfWork.CompleteAsync();
  }
  public async Task DeleteMovieAsync(Guid id)
  {
    var movie = await GetMovieOrThrowAsync(id, trackChanges: true);

    _unitOfWork.MovieRepository.Remove(movie);
    await _unitOfWork.CompleteAsync();
  }

  private async Task<MovieModel> GetMovieOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _unitOfWork.MovieRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Movie with id {id} was not found.");
  }

  private async Task<bool> IsMovieTitleUnique(string title)
  {
    return await _unitOfWork.MovieRepository.IsTitleUnique(title);
  }

  private async Task<bool> DoesMovieExist(Guid id)
  {
    return await _unitOfWork.MovieRepository.ExistsAsync(id);
  }

  private static void ApplyReviewLimit(MovieViewModel movie)
  {
    if (movie.Year <= DateTime.UtcNow.Year - 20)
    {
      movie.Reviews = [.. movie.Reviews.Take(5)];
    }
  }
}