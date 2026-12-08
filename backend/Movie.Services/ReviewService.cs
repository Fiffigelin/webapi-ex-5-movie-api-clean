using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Review;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Services.Mappers;

namespace Movie.Services;

public class ReviewService : IReviewService
{
  private readonly IUnitOfWork _unitOfWork;
  public ReviewService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

  public async Task<PagedResult<ReviewDto>> GetReviewsAsync(PagingParameters paging)
  {
    var reviews = await _unitOfWork.ReviewRepository.FetchAsync(paging);

    return reviews.Map(r => ReviewMapper.ToDto(r));
  }

  public async Task<ReviewDto> GetReviewAsync(Guid id)
  {
    var review = await GetReviewOrThrowAsync(id);

    return ReviewMapper.ToDto(review);
  }

  public async Task<PagedResult<ReviewDto>> GetReviewsByMovieAsync(Guid id, PagingParameters paging)
  {
    if (await DoesMovieExist(id) == false)
    {
      throw new NotFoundException($"Movie with id {id} was not found.");
    }

    var reviews = await _unitOfWork.ReviewRepository.FetchByMovieIdAsync(id, paging);

    return reviews.Map(r => ReviewMapper.ToDto(r));
  }

  public async Task<ReviewDto> CreateReviewAsync(Guid id, CreateReviewDto dto)
  {
    if (await DoesMovieExist(id) == false)
    {
      throw new NotFoundException($"Movie with id {id} was not found.");
    }

    var review = ReviewMapper.ToEntity(id, dto);

    _unitOfWork.ReviewRepository.Add(review);
    await _unitOfWork.CompleteAsync();

    return ReviewMapper.ToDto(review);
  }

  public async Task UpdateReviewAsync(Guid id, UpdateReviewDto dto)
  {
    var review = await GetReviewOrThrowAsync(id, trackChanges: true);

    review.ReviewerName = dto.ReviewerName;
    review.Comment = dto.Comment;
    review.Rating = dto.Rating;

    _unitOfWork.ReviewRepository.Update(review);
    await _unitOfWork.CompleteAsync();
  }

  public async Task DeleteReviewAsync(Guid id)
  {
    var review = await GetReviewOrThrowAsync(id, trackChanges: true);

    _unitOfWork.ReviewRepository.Remove(review);
    await _unitOfWork.CompleteAsync();
  }

  private async Task<Review> GetReviewOrThrowAsync(Guid id, bool trackChanges = false)
  {
    return await _unitOfWork.ReviewRepository.FetchByIdAsync(id, trackChanges)
      ?? throw new NotFoundException($"Review with id {id} was not found.");
  }

  private async Task<bool> DoesMovieExist(Guid id)
  {
    return await _unitOfWork.MovieRepository.ExistsAsync(id);
  }
}