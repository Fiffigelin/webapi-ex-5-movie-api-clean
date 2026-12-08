using Movie.Core.DTOs.Actor;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;

namespace Movie.Services.Tests;

public class ActorServiceTests
{
  private readonly UnitOfWorkFixture _f = new();
  private readonly ActorService _sut;
  private readonly Actor _actor = new() { Id = Guid.NewGuid(), Name = "Tom Hanks", BirthYear = 1956 };
  private readonly Guid _movieId = Guid.NewGuid();

  public ActorServiceTests() => _sut = new ActorService(_f.UnitOfWork.Object);

  private void ActorExists(bool tracked = false) =>
    _f.Actors.Setup(a => a.FetchByIdAsync(_actor.Id, tracked)).ReturnsAsync(_actor);

  [Fact]
  public async Task GetActorsAsync_MapsItemsAndKeepsPaging()
  {
    var paging = new PagingParameters();
    _f.Actors.Setup(a => a.FetchAsync(paging))
      .ReturnsAsync(new PagedResult<Actor> { Items = [_actor], TotalItems = 11, CurrentPage = 1, PageSize = 10 });

    var result = await _sut.GetActorsAsync(paging);

    Assert.Equal("Tom Hanks", Assert.Single(result.Items).Name);
    Assert.Equal(2, result.TotalPages);
  }

  [Fact]
  public async Task GetActorAsync_UnknownId_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetActorAsync(Guid.NewGuid()));

  [Fact]
  public async Task CreateActorAsync_ValidDto_AddsAndSaves()
  {
    var result = await _sut.CreateActorAsync(new CreateActorDto { Name = "Meg Ryan", BirthYear = 1961 });

    Assert.Equal("Meg Ryan", result.Name);
    _f.Actors.Verify(a => a.Add(It.Is<Actor>(x => x.Id == result.Id)), Times.Once);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task CreateActorAsync_FutureBirthYear_ThrowsBadRequest()
  {
    var dto = new CreateActorDto { Name = "Framtid", BirthYear = DateTime.UtcNow.Year + 1 };

    await Assert.ThrowsAsync<BadRequestException>(() => _sut.CreateActorAsync(dto));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task UpdateActorAsync_ChangesTrackedEntity()
  {
    ActorExists(tracked: true);

    await _sut.UpdateActorAsync(_actor.Id, new UpdateActorDto { Name = "Nytt namn", BirthYear = 1957 });

    Assert.Equal("Nytt namn", _actor.Name);
    Assert.Equal(1957, _actor.BirthYear);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task DeleteActorAsync_RemovesAndSaves()
  {
    ActorExists(tracked: true);

    await _sut.DeleteActorAsync(_actor.Id);

    _f.Actors.Verify(a => a.Remove(_actor), Times.Once);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task GetActorsByMovieAsync_UnknownMovie_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetActorsByMovieAsync(_movieId));

  [Fact]
  public async Task GetActorsByMovieAsync_MapsRoleAndName()
  {
    _f.MovieExists(_movieId);
    _f.Actors.Setup(a => a.FetchMovieActorsByMovieAsync(_movieId))
      .ReturnsAsync([new MovieActor { Actor = _actor, Role = "Forrest" }]);

    var item = Assert.Single(await _sut.GetActorsByMovieAsync(_movieId));

    Assert.Equal("Tom Hanks", item.Name);
    Assert.Equal("Forrest", item.Role);
  }

  [Fact]
  public async Task GetMovieActorAsync_UnknownId_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieActorAsync(Guid.NewGuid()));

  [Fact]
  public async Task AddActorToMovieAsync_Valid_AddsConnection()
  {
    ActorExists();
    _f.MovieExists(_movieId);

    var result = await _sut.AddActorToMovieAsync(_movieId, _actor.Id, new CreateMovieActorDto { Role = "Forrest" });

    Assert.Equal("Forrest", result.Role);
    _f.Actors.Verify(a => a.AddMovieActor(It.Is<MovieActor>(m => m.MovieId == _movieId)), Times.Once);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task AddActorToMovieAsync_AlreadyConnected_ThrowsConflict()
  {
    ActorExists();
    _f.MovieExists(_movieId);
    _f.Actors.Setup(a => a.MovieActorExistsAsync(_movieId, _actor.Id)).ReturnsAsync(true);

    await Assert.ThrowsAsync<ConflictException>(() =>
      _sut.AddActorToMovieAsync(_movieId, _actor.Id, new CreateMovieActorDto { Role = "X" }));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task AddActorToMovieAsync_FullDocumentary_ThrowsBadRequest()
  {
    ActorExists();
    _f.MovieExists(_movieId);
    _f.MovieIsDocumentary(_movieId);
    _f.Actors.Setup(a => a.Has10OrMoreActorsAsync(_movieId)).ReturnsAsync(true);

    await Assert.ThrowsAsync<BadRequestException>(() =>
      _sut.AddActorToMovieAsync(_movieId, _actor.Id, new CreateMovieActorDto { Role = "X" }));
    _f.VerifySaved(Times.Never());
  }
}
