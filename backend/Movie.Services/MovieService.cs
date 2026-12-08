using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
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
    var movie = await GetMovieOrThrowAsync(id, trackChanges: true);
    await EnsureNewTitleIsUniqueAsync(movie.Title, dto.Title);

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

  public async Task PatchMovieWithDetailAsync(
      Guid movieId,
      JsonPatchDocument<MoviePatchDto> patchDocument)
  {
    var movie = await _unitOfWork.MovieRepository.FetchMovieWithDetailsAsync(movieId);

    if (movie is null)
    {
      throw new NotFoundException("Movie not found.");
    }

    if (movie.MovieDetails is null)
    {
      throw new NotFoundException("Movie details not found.");
    }

    var dto = new MoviePatchDto
    {
      Title = movie.Title,
      Year = movie.Year,
      Duration = movie.Duration,
      Details = new MovieDetailsPatchDto
      {
        Synopsis = movie.MovieDetails.Synopsis,
        Language = movie.MovieDetails.Language,
        Budget = movie.MovieDetails.Budget
      }
    };

    var errors = new List<string>();

    patchDocument.ApplyTo(dto, error =>
        errors.Add(error.ErrorMessage));

    if (errors.Count > 0)
    {
      throw new BadRequestException(string.Join(" ", errors));
    }

    ValidatePatchResult(dto);
    await EnsureNewTitleIsUniqueAsync(movie.Title, dto.Title!);
    await EnsureDocumentaryBudgetAsync(movieId, dto.Details!.Budget);

    movie.Title = dto.Title!;
    movie.Year = dto.Year!.Value;
    movie.Duration = dto.Duration!.Value;

    movie.MovieDetails.Synopsis = dto.Details!.Synopsis!;
    movie.MovieDetails.Language = dto.Details.Language!;
    movie.MovieDetails.Budget = dto.Details.Budget;

    await _unitOfWork.CompleteAsync();
  }

  // Samma titel som innan är ok, annars får den inte krocka med en annan film
  // Testerna visade luckor i min kod
  private async Task EnsureNewTitleIsUniqueAsync(string currentTitle, string newTitle)
  {
    if (string.Equals(currentTitle, newTitle, StringComparison.OrdinalIgnoreCase))
      return;

    if (await IsMovieTitleUnique(newTitle) == false)
    {
      throw new ConflictException($"A movie with the title {newTitle} already exists.");
    }
  }

  private async Task EnsureDocumentaryBudgetAsync(Guid movieId, int? budget)
  {
    if (budget is null or <= 1000000)
      return;

    var genres = await _unitOfWork.GenreRepository.FetchGenresByMovieAsync(movieId);

    if (genres.Any(g => g.Genre.Name == "Documentary"))
    {
      throw new BadRequestException(
        "Movie with genre 'Documentary' cannot have a budget over 1 million.");
    }
  }

  private static void ValidatePatchResult(MoviePatchDto dto)
  {
    var results = new List<ValidationResult>();
    Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);

    // Validator går inte in i nästlade objekt av sig själv
    if (dto.Details is not null)
    {
      Validator.TryValidateObject(
        dto.Details, new ValidationContext(dto.Details), results, validateAllProperties: true);
    }

    if (results.Count > 0)
    {
      throw new BadRequestException(string.Join(" ", results.Select(r => r.ErrorMessage)));
    }
  }
}
