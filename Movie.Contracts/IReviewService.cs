using Movie.Core.DTOs.Review;
using Movie.Core.Paging;

namespace Movie.Contracts;

public interface IReviewService
{
  Task<PagedResult<ReviewDto>> GetReviewsAsync(PagingParameters paging);
  Task<ReviewDto> GetReviewAsync(Guid id);
  Task<PagedResult<ReviewDto>> GetReviewsByMovieAsync(Guid id, PagingParameters paging);

  Task<ReviewDto> CreateReviewAsync(Guid id, CreateReviewDto dto);
  Task UpdateReviewAsync(Guid id, UpdateReviewDto dto);
  Task DeleteReviewAsync(Guid id);
}