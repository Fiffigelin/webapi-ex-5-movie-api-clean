using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movie.Contracts;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Paging;
using Movie.Core.ViewModels;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
  private readonly IServiceManager _service;

  public MoviesController(IServiceManager service)
  {
    _service = service;
  }

  /// <summary>
  /// Hämtar alla filmer. Filmerna kan filtreras efter genre, årtal och skådespelare.
  /// </summary>
  /// <param name="genre">Filtrera filmer efter genre.</param>
  /// <param name="year">Filtrera filmer efter premiärår.</param>
  /// <param name="actor">Filtrera filmer efter skådespelarens namn.</param>
  /// /// <param name="paging">Parametrar för paginering.</param>
  /// <returns>En lista med filmer som matchar angivna filter.</returns>
  [HttpGet]
  public async Task<ActionResult<PagedResult<MovieDto>>> GetFilteredMovies(
    [FromQuery] string? genre,
    [FromQuery] int? year,
    [FromQuery] string? actor,
    [FromQuery] PagingParameters paging)
  {
    var result = await _service.MovieService.GetFiltreredMoviesAsync(genre, year, actor, paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en film baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmen som ska hämtas.</param>
  /// <returns>Filmens grundläggande information.</returns>
  [HttpGet("{id}")]
  public async Task<ActionResult<MovieDto>> GetMovie(Guid id)
  {
    var result = await _service.MovieService.GetMovieAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Skapar en ny film med grundläggande information.
  /// </summary>
  /// <param name="dto">Filmens titel, premiärår och speltid.</param>
  /// <returns>Den skapade filmen.</returns>
  [HttpPost]
  public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieDto dto)
  {
    var result = await _service.MovieService.CreateMovieAsync(dto);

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
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateMovie(Guid id, UpdateMovieDto dto)
  {
    await _service.MovieService.UpdateMovieAsync(id, dto);

    return NoContent();
  }

  /// <summary>
  /// Uppdaterar utvalda fält av informationen för en befintlig film samt detaljerna.
  /// </summary>
  /// <param name="id">ID för filmen som ska uppdateras.</param>
  /// <param name="patchDocument">JSON Patch för gällande film och filmdetaljer.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om filmen eller detaljerna inte hittades.</returns>
  [HttpPatch("{id:guid}")]
  [MapToApiVersion("2.0")]
  [Consumes("application/json-patch+json")]
  public async Task<IActionResult> PatchMovie(
    Guid id,
    [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
  {
    await _service.MovieService.PatchMovieWithDetailAsync(
        id, patchDocument);

    return NoContent();
  }


  /// <summary>
  /// Tar bort en film baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för filmen som ska tas bort.</param>
  /// <returns>204 om filmen togs bort, annars 404 om filmen inte hittades.</returns>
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