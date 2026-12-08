using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.Review;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.ViewModels;

namespace Movie.Services.Tests;

public class MovieServiceTests
{
  private readonly UnitOfWorkFixture _f = new();
  private readonly MovieService _sut;
  private readonly MovieModel _movie = new()
  {
    Id = Guid.NewGuid(),
    Title = "Alien",
    Year = 1979,
    Duration = TimeSpan.FromHours(2),
    MovieDetails = new MovieDetails { Synopsis = "I rymden.", Language = "English", Budget = 500 }
  };

  public MovieServiceTests()
  {
    _sut = new MovieService(_f.UnitOfWork.Object);
    _f.Movies.Setup(m => m.FetchByIdAsync(_movie.Id, It.IsAny<bool>())).ReturnsAsync(_movie);
    _f.Movies.Setup(m => m.FetchMovieWithDetailsAsync(_movie.Id)).ReturnsAsync(_movie);
  }

  private UpdateMovieDto Update(string title) =>
    new() { Title = title, Year = 1980, Duration = TimeSpan.FromHours(2) };

  [Fact]
  public async Task GetMovieAsync_ReturnsDto() =>
    Assert.Equal("Alien", (await _sut.GetMovieAsync(_movie.Id)).Title);

  [Fact]
  public async Task GetMovieAsync_UnknownId_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieAsync(Guid.NewGuid()));

  [Fact]
  public async Task GetMovieDetailByMovie_NoDetails_ThrowsNotFound()
  {
    _f.MovieExists(_movie.Id);

    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieDetailByMovie(_movie.Id));
  }

  [Fact]
  public async Task CreateMovieAsync_UniqueTitle_Saves()
  {
    _f.Movies.Setup(m => m.IsTitleUnique("Heat")).ReturnsAsync(true);

    var result = await _sut.CreateMovieAsync(new CreateMovieDto { Title = "Heat", Year = 1995 });

    Assert.Equal("Heat", result.Title);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task CreateMovieAsync_DuplicateTitle_ThrowsConflict()
  {
    await Assert.ThrowsAsync<ConflictException>(() =>
      _sut.CreateMovieAsync(new CreateMovieDto { Title = "Alien" }));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task UpdateMovieAsync_SameTitle_IsAllowed()
  {
    await _sut.UpdateMovieAsync(_movie.Id, Update("Alien"));

    Assert.Equal(1980, _movie.Year);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task UpdateMovieAsync_TakenTitle_ThrowsConflict() =>
    await Assert.ThrowsAsync<ConflictException>(() => _sut.UpdateMovieAsync(_movie.Id, Update("Heat")));

  [Fact]
  public async Task DeleteMovieAsync_RemovesAndSaves()
  {
    await _sut.DeleteMovieAsync(_movie.Id);

    _f.Movies.Verify(m => m.Remove(_movie), Times.Once);
    _f.VerifySaved(Times.Once());
  }

  [Theory]
  [InlineData(0, 5)]   // gammal film begränsas till 5
  [InlineData(1, 8)]   // 19 år gammal begränsas inte
  public async Task GetViewModelAsync_AppliesReviewLimit(int yearsAfterLimit, int expected)
  {
    var vm = new MovieViewModel
    {
      Title = "Test movie",
      Year = DateTime.UtcNow.Year - 20 + yearsAfterLimit,
      Duration = TimeSpan.FromHours(1),
      Details = new() { Synopsis = "This is a test movie", Language = "Cypress" },
      Genres = [],
      Actors = [],
      Reviews = [.. Enumerable.Range(0, 8).Select(_ => new ReviewDto { ReviewerName = "a", Comment = "b" })]
    };
    _f.Movies.Setup(m => m.FetchViewModelByIdAsync(_movie.Id)).ReturnsAsync(vm);

    var result = await _sut.GetViewModelAsync(_movie.Id);

    Assert.Equal(expected, result.Reviews.Count());
  }

  [Fact]
  public async Task Patch_ValidChange_UpdatesAndSaves()
  {
    var patch = new JsonPatchDocument<MoviePatchDto>();
    patch.Replace(m => m.Year, 1980);

    await _sut.PatchMovieWithDetailAsync(_movie.Id, patch);

    Assert.Equal(1980, _movie.Year);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task Patch_InvalidYear_ThrowsBadRequest()
  {
    var patch = new JsonPatchDocument<MoviePatchDto>();
    patch.Replace(m => m.Year, 1500);

    await Assert.ThrowsAsync<BadRequestException>(() => _sut.PatchMovieWithDetailAsync(_movie.Id, patch));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task Patch_RemovedTitle_ThrowsBadRequest()
  {
    var patch = new JsonPatchDocument<MoviePatchDto>();
    patch.Remove(m => m.Title);

    await Assert.ThrowsAsync<BadRequestException>(() => _sut.PatchMovieWithDetailAsync(_movie.Id, patch));
  }
}
