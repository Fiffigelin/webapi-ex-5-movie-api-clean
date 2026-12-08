using Movie.Core.DTOs.Review;
using Movie.Core.Exceptions;
using Movie.Core.Models;

namespace Movie.Services.Tests;

public class ReviewServiceTests
{
  private readonly UnitOfWorkFixture _f = new();
  private readonly ReviewService _sut;
  private readonly Review _review = new() { Id = Guid.NewGuid(), ReviewerName = "Anna", Rating = 3 };
  private readonly Guid _movieId = Guid.NewGuid();

  public ReviewServiceTests()
  {
    _sut = new ReviewService(_f.UnitOfWork.Object);
    _f.Reviews.Setup(r => r.FetchByIdAsync(_review.Id, It.IsAny<bool>())).ReturnsAsync(_review);
  }

  [Fact]
  public async Task GetReviewAsync_UnknownId_ThrowsNotFound() =>
    await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetReviewAsync(Guid.NewGuid()));

  [Fact]
  public async Task CreateReviewAsync_UnknownMovie_ThrowsNotFound()
  {
    await Assert.ThrowsAsync<NotFoundException>(() =>
      _sut.CreateReviewAsync(_movieId, new CreateReviewDto { ReviewerName = "A", Comment = "B", Rating = 4 }));
    _f.VerifySaved(Times.Never());
  }

  [Fact]
  public async Task CreateReviewAsync_Valid_Saves()
  {
    _f.MovieExists(_movieId);

    var result = await _sut.CreateReviewAsync(
      _movieId, new CreateReviewDto { ReviewerName = "A", Comment = "B", Rating = 4 });

    Assert.Equal(4, result.Rating);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task UpdateReviewAsync_ChangesEntity()
  {
    await _sut.UpdateReviewAsync(_review.Id, new UpdateReviewDto { ReviewerName = "Bo", Comment = "Ok", Rating = 5 });

    Assert.Equal("Bo", _review.ReviewerName);
    Assert.Equal(5, _review.Rating);
    _f.VerifySaved(Times.Once());
  }

  [Fact]
  public async Task DeleteReviewAsync_RemovesAndSaves()
  {
    await _sut.DeleteReviewAsync(_review.Id);

    _f.Reviews.Verify(r => r.Remove(_review), Times.Once);
    _f.VerifySaved(Times.Once());
  }
}
