using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Contracts;
using Movie.Core.DTOs.Review;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
  private readonly IServiceManager _service;
  private readonly ILogger<ReviewsController> _logger;

  public ReviewsController(IServiceManager service, ILogger<ReviewsController> logger)
  {
    _service = service;
    _logger = logger;
  }
  /// <summary>
  /// Hämtar alla recensioner som finns registrerade.
  /// </summary>
  /// <returns>En lista med samtliga recensioner.</returns>
  [HttpGet]
  public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(
    [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar recensioner");

    var result = await _service.ReviewService.GetReviewsAsync(paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en recension baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för recensionen som ska hämtas.</param>
  /// <returns>Recensionens namn, kommentar och betyg.</returns>
  [HttpGet("{id}")]
  public async Task<ActionResult<ReviewDto>> GetReview(Guid id)
  {
    _logger.LogInformation("Hämtar recension {ReviewId}", id);

    var result = await _service.ReviewService.GetReviewAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar alla recensioner som tillhör en specifik film.
  /// </summary>
  /// <param name="id">ID för filmen vars recensioner ska hämtas.</param>
  /// /// <param name="paging">Parametrar för paginering.</param>
  /// <returns>En lista med filmens recensioner.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movies/{id:guid}/reviews")]
  public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsByMovie(Guid id,
  [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar recensioner för film {MovieId}", id);

    var result = await _service.ReviewService.GetReviewsByMovieAsync(id, paging);

    return Ok(result);
  }

  /// <summary>
  /// Skapar en ny recension för en befintlig film.
  /// </summary>
  /// <param name="id">ID för filmen som recensionen ska kopplas till.</param>
  /// <param name="dto">Recensentens namn, kommentar och betyg.</param>
  /// <returns>Den skapade recensionen.</returns>
  [HttpPost("~/api/v{version:apiVersion}/movies/{id:guid}/reviews")]
  public async Task<ActionResult<ReviewDto>> CreateReview(Guid id, CreateReviewDto dto)
  {
    var result = await _service.ReviewService.CreateReviewAsync(id, dto);

    _logger.LogInformation("Skapade recension {ReviewId} för film {MovieId}", result.Id, id);

    return CreatedAtAction(
      nameof(GetReview),
      new { id = result.Id },
      result);
  }

  /// <summary>
  /// Uppdaterar en befintlig recension.
  /// </summary>
  /// <param name="id">ID för recensionen som ska uppdateras.</param>
  /// <param name="dto">Recensionens nya namn, kommentar och betyg.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om recensionen inte hittades.</returns>
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateReview(Guid id, UpdateReviewDto dto)
  {
    await _service.ReviewService.UpdateReviewAsync(id, dto);

    _logger.LogInformation("Uppdaterade recension {ReviewId}", id);

    return NoContent();
  }

  /// <summary>
  /// Tar bort en recension baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för recensionen som ska tas bort.</param>
  /// <returns>204 om recensionen togs bort, annars 404 om den inte hittades.</returns>
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteReview(Guid id)
  {
    await _service.ReviewService.DeleteReviewAsync(id);

    _logger.LogInformation("Tog bort recension {ReviewId}", id);

    return NoContent();
  }
}