using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Contracts;
using Movie.Core.DTOs.Genre;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize(Roles = "admin,super-user")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class GenreController : ControllerBase
{
  private readonly IServiceManager _service;
  private readonly ILogger<GenreController> _logger;

  public GenreController(IServiceManager service, ILogger<GenreController> logger)
  {
    _service = service;
    _logger = logger;
  }

  /// <summary>
  /// Hämtar alla tillgängliga filmgenrer.
  /// </summary>
  /// <returns>En lista med samtliga genrer.</returns>
  [HttpGet]
  public async Task<ActionResult<PagedResult<GenreDto>>> GetGenres(
    [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar genrer");

    var result = await _service.GenreService.GetGenresAsync(paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en genre baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för genren som ska hämtas.</param>
  /// <returns>Genrens ID och namn.</returns>
  [HttpGet("{id}")]
  public async Task<ActionResult<GenreDto>> GetGenre(Guid id)
  {
    _logger.LogInformation("Hämtar genre {GenreId}", id);

    var result = await _service.GenreService.GetGenreAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Skapar en ny filmgenre. Genrenamnet måste vara unikt.
  /// </summary>
  /// <param name="dto">Den nya genrens namn.</param>
  /// <returns>Den skapade genren.</returns>
  [HttpPost]
  public async Task<ActionResult<GenreDto>> CreateGenre(CreateGenreDto dto)
  {
    var result = await _service.GenreService.CreateGenreAsync(dto);

    _logger.LogInformation("Skapade genre {GenreId}", result.Id);

    return CreatedAtAction(
      nameof(GetGenre),
      new { id = result.Id },
      result);
  }

  /// <summary>
  /// Uppdaterar namnet på en befintlig genre.
  /// </summary>
  /// <param name="id">ID för genren som ska uppdateras.</param>
  /// <param name="dto">Genrens nya namn.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om genren inte hittades.</returns>
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateGenre(Guid id, UpdateGenreDto dto)
  {
    await _service.GenreService.UpdateGenreAsync(id, dto);

    _logger.LogInformation("Uppdaterade genre {GenreId}", id);

    return NoContent();
  }

  /// <summary>
  /// Tar bort en genre baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för genren som ska tas bort.</param>
  /// <returns>204 om genren togs bort, annars 404 om den inte hittades.</returns>
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteGenre(Guid id)
  {
    await _service.GenreService.DeleteGenreAsync(id);

    _logger.LogInformation("Tog bort genre {GenreId}", id);

    return NoContent();
  }

  /// <summary>
  /// Hämtar alla genrer som är kopplade till en specifik film.
  /// </summary>
  /// <param name="id">ID för filmen vars genrer ska hämtas.</param>
  /// /// <param name="paging">Parametrar för paginering.</param>
  /// <returns>En lista med filmens genrer.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movies/{id:guid}/genre")]
  public async Task<ActionResult<PagedResult<GenreDto>>> GetGenreByMovie(Guid id,
  [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar genrer för film {MovieId}", id);

    var result = await _service.GenreService.GetGenresByMovieAsync(id, paging);

    return Ok(result);
  }

  /// <summary>
  /// Kopplar en befintlig genre till en film.
  /// En genre kan inte kopplas till samma film flera gånger.
  /// </summary>
  /// <param name="movieId">ID för filmen som genren ska kopplas till.</param>
  /// <param name="genreId">ID för genren som ska kopplas till filmen.</param>
  /// <returns>204 om kopplingen skapades, annars 409 om genren redan är kopplad.</returns>
  [HttpPost("~/api/v{version:apiVersion}/movie/{movieId:guid}/genre/{genreId:guid}")]
  public async Task<ActionResult<GenreDto>> AddGenreToMovie(Guid movieId, Guid genreId)
  {
    var result = await _service.GenreService.AddToMovieAsync(movieId, genreId);

    _logger.LogInformation("Kopplade genre {GenreId} till film {MovieId}", genreId, movieId);

    return CreatedAtAction(
    nameof(GetGenre),
    new { id = result.Id },
    result);
  }
}