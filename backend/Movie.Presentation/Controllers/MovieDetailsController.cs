using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Contracts;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize(Roles = "admin,super-user")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class MovieDetailsController : ControllerBase
{
  private readonly IServiceManager _service;
  private readonly ILogger<MovieDetailsController> _logger;

  public MovieDetailsController(IServiceManager service, ILogger<MovieDetailsController> logger)
  {
    _service = service;
    _logger = logger;
  }

  /// <summary>
  /// Hämtar alla filmdetaljer som finns registrerade.
  /// </summary>
  /// <returns>En lista med filmdetaljer, inklusive synopsis, språk och budget.</returns>
  [HttpGet]
  public async Task<ActionResult<PagedResult<MovieDetailsDto>>> GetMovieDetails(
    [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar filmdetaljer");

    var result = await _service.MovieDetailService.GetMovieDetailsAsync(paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar filmdetaljer baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmdetaljerna som ska hämtas.</param>
  /// <returns>Filmens synopsis, språk och budget.</returns>
  [HttpGet("{id}")]
  public async Task<ActionResult<MovieDetailsDto>> GetMovieDetail(Guid id)
  {
    _logger.LogInformation("Hämtar filmdetaljer {MovieDetailId}", id);

    var result = await _service.MovieDetailService.GetMovieDetailAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Skapar detaljerad information för en befintlig film.
  /// </summary>
  /// <param name="movieId">ID för filmen som filmdetaljerna ska kopplas till.</param>
  /// <param name="dto">Filmens synopsis, språk och budget.</param>
  /// <returns>De skapade filmdetaljerna.</returns>
  [HttpPost("~/api/v{version:apiVersion}/movies/{movieId:guid}/moviedetails")]
  public async Task<ActionResult<MovieDetailsDto>> CreateMovieDetail(Guid movieId, CreateMovieDetailsDto dto)
  {
    var result = await _service.MovieDetailService.CreateMovieDetailAsync(movieId, dto);

    _logger.LogInformation("Skapade filmdetaljer {MovieDetailId} för film {MovieId}", result.Id, movieId);

    return CreatedAtAction(
      nameof(GetMovieDetail),
      new { id = result.Id },
      result);
  }

  /// <summary>
  /// Uppdaterar filmdetaljerna för en befintlig film.
  /// </summary>
  /// <param name="id">ID för filmdetaljerna som ska uppdateras.</param>
  /// <param name="dto">De nya uppgifterna om filmens synopsis, språk och budget.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om filmdetaljerna inte hittades.</returns>
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateMovieDetail(Guid id, UpdateMovieDetailsDto dto)
  {
    await _service.MovieDetailService.UpdateMovieDetailAsync(id, dto);

    _logger.LogInformation("Uppdaterade filmdetaljer {MovieDetailId}", id);

    return NoContent();
  }

  /// <summary>
  /// Tar bort filmdetaljer baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmdetaljerna som ska tas bort.</param>
  /// <returns>204 om filmdetaljerna togs bort, annars 404 om de inte hittades.</returns>
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteMovieDetail(Guid id)
  {
    await _service.MovieDetailService.DeleteMovieDetailAsync(id);

    _logger.LogInformation("Tog bort filmdetaljer {MovieDetailId}", id);

    return NoContent();
  }
}