using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Exceptions;
using Movie.Core.Models;

namespace Movie.Services.Tests;

public class MovieDetailServiceTests
{
  private readonly UnitOfWorkFixture _f = new();
  private readonly MovieDetailService _sut;
  private readonly Guid _movieId = Guid.NewGuid();
  private readonly MovieDetails _detail;

  public MovieDetailServiceTests()
  {
    _sut = new MovieDetailService(_f.UnitOfWork.Object);
    _detail = new MovieDetails { Id = Guid.NewGuid(), MovieId = _movieId, Synopsis = "abc", Language = "abc" };
    _f.Details.Setup(d => d.FetchByIdAsync(_detail.Id, It.IsAny<bool>())).ReturnsAsync(_detail);
  }

  private static CreateMovieDetailsDto Create(int budget) =>
    new() { Synopsis = "Handling", Language = "Svenska", Budget = budget };

  private static UpdateMovieDetailsDto Update(int budget) =>
    new() { Synopsis = "Ny", Language = "Svenska", Budget = budget };

  [Fact]
  public async Task GetMovieDetailAsync_UnknownId_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieDetailAsync(Guid.NewGuid()));

  [Fact]
  public async Task Create_Valid_Saves()
  {
    _f.MovieExists(_movieId);

    var result = await _sut.CreateMovieDetailAsync(_movieId, Create(100));

    Assert.Equal(100, result.Budget);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task Create_NegativeBudget_ThrowsBadRequest() =>
    await Assert.ThrowsAsync<BadRequestException>(() => _sut.CreateMovieDetailAsync(_movieId, Create(-1)));

  [Fact]
  public async Task Create_DetailsAlreadyExist_ThrowsConflict()
  {
    _f.MovieExists(_movieId);
    _f.Movies.Setup(m => m.DetailExistsByMovie(_movieId)).ReturnsAsync(true);

    await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateMovieDetailAsync(_movieId, Create(1)));
  }

  [Fact]
  public async Task Update_DocumentaryOverBudget_ThrowsBadRequest()
  {
    _f.MovieIsDocumentary(_movieId);

    await Assert.ThrowsAsync<BadRequestException>(() =>
      _sut.UpdateMovieDetailAsync(_detail.Id, Update(1_000_001)));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task Update_Valid_ChangesEntity()
  {
    await _sut.UpdateMovieDetailAsync(_detail.Id, Update(5));

    Assert.Equal("Ny", _detail.Synopsis);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task Delete_RemovesAndSaves()
  {
    await _sut.DeleteMovieDetailAsync(_detail.Id);

    _f.Details.Verify(d => d.Remove(_detail), Times.Once);
    _f.VerifySaved(Times.Once());
  }
}
