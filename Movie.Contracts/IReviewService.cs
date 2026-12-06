using Movie.Core.DTOs.Review;

namespace Movie.Contracts;

public interface IReviewService
{
  Task<IEnumerable<ReviewDto>> GetReviewsAsync();
  Task<ReviewDto> GetReviewAsync(Guid id);
  Task<IEnumerable<ReviewDto>> GetReviewsByMovieAsync(Guid id);

  Task<ReviewDto> CreateReviewAsync(Guid id, CreateReviewDto dto);
  Task UpdateReviewAsync(Guid id, UpdateReviewDto dto);
  Task DeleteReviewAsync(Guid id);
}