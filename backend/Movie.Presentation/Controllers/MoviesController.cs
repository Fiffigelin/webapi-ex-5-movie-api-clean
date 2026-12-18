using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Paging;
using Movie.Core.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
  private readonly IServiceManager _service;
  private readonly ILogger<MoviesController> _logger;

  public MoviesController(IServiceManager service, ILogger<MoviesController> logger)
  {
    _service = service;
    _logger = logger;
  }

  /// <summary>
  /// Hämtar alla filmer. Filmerna kan filtreras efter genre, årtal och skådespelare.
  /// </summary>
  /// <param name="genre">Filtrera filmer efter genre.</param>
  /// <param name="year">Filtrera filmer efter premiärår.</param>
  /// <param name="actor">Filtrera filmer efter skådespelarens namn.</param>
  /// /// <param name="paging">Parametrar för paginering.</param>
  /// <returns>En lista med filmer som matchar angivna filter.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpGet]
  public async Task<ActionResult<PagedResult<MovieDto>>> GetFilteredMovies(
    [FromQuery] string? genre,
    [FromQuery] int? year,
    [FromQuery] string? actor,
    [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar filer med filter: genre={Genre}, year={Year}, actor={Actor}", genre, year, actor);
    var result = await _service.MovieService.GetFiltreredMoviesAsync(genre, year, actor, paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en film baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmen som ska hämtas.</param>
  /// <returns>Filmens grundläggande information.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpGet("{id}")]
  public async Task<ActionResult<MovieDto>> GetMovie(Guid id)
  {
    _logger.LogInformation("Hämtar film {MovieId}", id);

    var result = await _service.MovieService.GetMovieAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Skapar en ny film med grundläggande information.
  /// </summary>
  /// <param name="dto">Filmens titel, premiärår och speltid.</param>
  /// <returns>Den skapade filmen.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpPost]
  public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieDto dto)
  {
    var result = await _service.MovieService.CreateMovieAsync(dto);

    _logger.LogInformation("Skapade film {MovieId}", result.Id);

    return CreatedAtAction(
      nameof(GetMovie),
      new { id = result.Id },
      result);
  }

  /// <summary>
  /// Uppdaterar informationen för en befintlig film.
  /// </summary>
  /// <param name="id">ID för filmen som ska uppdateras.</param>
  /// <param name="dto">Filmens nya titel, premiärår och speltid.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om filmen inte hittades.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateMovie(Guid id, UpdateMovieDto dto)
  {
    await _service.MovieService.UpdateMovieAsync(id, dto);

    _logger.LogInformation("Uppdaterade film {MovieId}", id);

    return NoContent();
  }

  /// <summary>
  /// Uppdaterar utvalda fält av informationen för en befintlig film samt detaljerna.
  /// </summary>
  /// <param name="id">ID för filmen som ska uppdateras.</param>
  /// <param name="patchDocument">JSON Patch för gällande film och filmdetaljer.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om filmen eller detaljerna inte hittades.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpPatch("{id:guid}")]
  [MapToApiVersion("2.0")]
  [Consumes("application/json-patch+json")]
  public async Task<IActionResult> PatchMovie(
    Guid id,
    [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
  {
    await _service.MovieService.PatchMovieWithDetailAsync(
        id, patchDocument);

    _logger.LogInformation("Tog bort film {MovieId}", id);

    return NoContent();
  }


  /// <summary>
  /// Tar bort en film baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmen som ska tas bort.</param>
  /// <returns>204 om filmen togs bort, annars 404 om filmen inte hittades.</returns>
  [Authorize(Roles = "super-user")]
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteMovie(Guid id)
  {
    await _service.MovieService.DeleteMovieAsync(id);

    return NoContent();
  }

  /// <summary>
  /// Hämtar detaljerad information om en film baserat på filmens ID.
  /// </summary>
  /// <param name="id">ID för filmen vars detaljer ska hämtas.</param>
  /// <returns>Filmens synopsis, språk och budget.</returns>
  [Authorize(Roles = "admin,super-user")]
  [HttpGet("~/api/v{version:apiVersion}/movies/{id:guid}/moviedetails")]
  public async Task<ActionResult<MovieDetailsDto>> GetMovieDetailByMovie(Guid id)
  {
    var result = await _service.MovieService.GetMovieDetailByMovie(id);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar alla kompletta filmer med filmdetaljer, genrer, skådespelare och recensioner.
  /// Endast filmer med minst en skådespelare och tillhörande filmdetaljer inkluderas.
  /// </summary>
  /// <returns>En lista med kompletta filmer och tillhörande information.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movies-view")]
  public async Task<ActionResult<PagedResult<MovieViewModel>>> GetMoviesViewModel(
    [FromQuery] PagingParameters paging)
  {
    var result = await _service.MovieService.GetViewModelsAsync(paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en komplett film baserat på dess ID, inklusive filmdetaljer, genrer,
  /// skådespelare och recensioner.
  /// </summary>
  /// <param name="id">ID för filmen som ska hämtas.</param>
  /// <returns>Filmen med tillhörande information.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movies-view/{id:guid}")]
  public async Task<ActionResult<MovieViewModel>> GetMovieViewModel(Guid id)
  {
    var result = await _service.MovieService.GetViewModelAsync(id);

    return Ok(result);
  }
}