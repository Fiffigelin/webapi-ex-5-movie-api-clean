using Movie.Core.DTOs.Genre;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Services.Tests;

public class GenreServiceTests
{
  private readonly UnitOfWorkFixture _f = new();
  private readonly GenreService _sut;
  private readonly Genre _genre = new() { Id = Guid.NewGuid(), Name = "Drama" };
  private readonly Guid _movieId = Guid.NewGuid();

  public GenreServiceTests()
  {
    _sut = new GenreService(_f.UnitOfWork.Object);
    _f.Genres.Setup(g => g.FetchByIdAsync(_genre.Id, It.IsAny<bool>())).ReturnsAsync(_genre);
  }

  [Fact]
  public async Task GetGenresByMovieAsync_UnknownMovie_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() =>
      _sut.GetGenresByMovieAsync(_movieId, new PagingParameters()));

  [Fact]
  public async Task CreateGenreAsync_DuplicateName_ThrowsConflict()
  {
    _f.Genres.Setup(g => g.NameExistsAsync("Drama")).ReturnsAsync(true);

    await Assert.ThrowsAsync<ConflictException>(() =>
      _sut.CreateGenreAsync(new CreateGenreDto { Name = "Drama" }));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task AddToMovieAsync_Valid_Saves()
  {
    _f.MovieExists(_movieId);

    await _sut.AddToMovieAsync(_movieId, _genre.Id);

    _f.Genres.Verify(g => g.AddMovieGenre(
      It.Is<MovieGenre>(x => x.MovieId == _movieId && x.GenreId == _genre.Id)), Times.Once);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task AddToMovieAsync_AlreadyAdded_ThrowsConflict()
  {
    _f.MovieExists(_movieId);
    _f.Genres.Setup(g => g.MovieGenreExistsAsync(_movieId, _genre.Id)).ReturnsAsync(true);

    await Assert.ThrowsAsync<ConflictException>(() => _sut.AddToMovieAsync(_movieId, _genre.Id));
  }

  [Fact]
  public async Task UpdateGenreAsync_SameName_IsAllowed()
  {
    _f.Genres.Setup(g => g.NameExistsAsync("Drama")).ReturnsAsync(true);

    await _sut.UpdateGenreAsync(_genre.Id, new UpdateGenreDto { Name = "Drama" });

    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task DeleteGenreAsync_RemovesAndSaves()
  {
    await _sut.DeleteGenreAsync(_genre.Id);

    _f.Genres.Verify(g => g.Remove(_genre), Times.Once);
    _f.VerifySaved(Times.Once());
  }
}
