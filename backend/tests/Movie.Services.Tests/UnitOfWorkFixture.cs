using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Services.Tests;

// xunit skapar en ny testklass per test, så varje test får egna mockar
// ett ihopkok av AI, diverse artiklar och böner till kodguden
public class UnitOfWorkFixture
{
  public Mock<IUnitOfWork> UnitOfWork { get; } = new();
  public Mock<IMovieRepository> Movies { get; } = new();
  public Mock<IMovieDetailsRepository> Details { get; } = new();
  public Mock<IActorRepository> Actors { get; } = new();
  public Mock<IGenreRepository> Genres { get; } = new();
  public Mock<IReviewRepository> Reviews { get; } = new();

  public UnitOfWorkFixture()
  {
    UnitOfWork.SetupGet(u => u.MovieRepository).Returns(Movies.Object);
    UnitOfWork.SetupGet(u => u.MovieDetailsRepository).Returns(Details.Object);
    UnitOfWork.SetupGet(u => u.ActorRepository).Returns(Actors.Object);
    UnitOfWork.SetupGet(u => u.GenreRepository).Returns(Genres.Object);
    UnitOfWork.SetupGet(u => u.ReviewRepository).Returns(Reviews.Object);

    Genres.Setup(g => g.FetchGenresByMovieAsync(It.IsAny<Guid>())).ReturnsAsync([]);
  }

  public void MovieExists(Guid id) =>
    Movies.Setup(m => m.ExistsAsync(id)).ReturnsAsync(true);

  public void MovieIsDocumentary(Guid movieId) =>
    Genres.Setup(g => g.FetchGenresByMovieAsync(movieId))
      .ReturnsAsync([new MovieGenre { MovieId = movieId, Genre = new Genre { Name = "Documentary" } }]);

  public void VerifySaved(Times times) =>
    UnitOfWork.Verify(u => u.CompleteAsync(), times);
}
