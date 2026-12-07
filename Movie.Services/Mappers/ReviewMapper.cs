using Movie.Core.DTOs.Review;
using Movie.Core.Models;

namespace Movie.Services.Mappers;

public static class ReviewMapper
{
  public static ReviewDto ToDto(Review data) => new()
  {
    Id = data.Id,
    ReviewerName = data.ReviewerName,
    Comment = data.Comment,
    Rating = data.Rating,
    CreatedAt = data.CreatedAt
  };

  public static Review ToEntity(Guid movieId, CreateReviewDto dto) => new()
  {
    Id = Guid.NewGuid(),
    ReviewerName = dto.ReviewerName,
    Comment = dto.Comment,
    Rating = dto.Rating,
    MovieId = movieId
  };
}