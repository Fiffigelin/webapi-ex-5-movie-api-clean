using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Contracts;
using Movie.Core.DTOs.Actor;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[ApiVersion("1.0")]
[ApiVersion("2.0")]
[Authorize(Roles = "admin,super-user")]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
  private readonly IServiceManager _service;
  private readonly ILogger<ActorsController> _logger;

  public ActorsController(IServiceManager service, ILogger<ActorsController> logger)
  {
    _service = service;
    _logger = logger;
  }


  /// <summary>
  /// Hämtar alla skådespelare.
  /// </summary>
  /// <returns>En lista med samtliga skådespelare.</returns>
  [HttpGet]
  public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
    [FromQuery] PagingParameters paging)
  {
    _logger.LogInformation("Hämtar skådespelare");

    var result = await _service.ActorService.GetActorsAsync(paging);

    return Ok(result);
  }

  /// <summary>
  /// Hämtar en skådespelare baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för skådespelaren som ska hämtas.</param>
  /// <returns>Skådespelarens namn och födelseår.</returns>
  [HttpGet("{id}")]
  public async Task<ActionResult<ActorDto>> GetActor(Guid id)
  {
    _logger.LogInformation("Hämtar skådespelare {ActorId}", id);

    var result = await _service.ActorService.GetActorAsync(id);

    return Ok(result);
  }

  /// <summary>
  /// Skapar en ny skådespelare.
  /// </summary>
  /// <param name="dto">Skådespelarens namn och födelseår.</param>
  /// <returns>Den skapade skådespelaren.</returns>
  [HttpPost]
  public async Task<ActionResult<ActorDto>> CreateActor(CreateActorDto dto)
  {
    var result = await _service.ActorService.CreateActorAsync(dto);

    _logger.LogInformation("Skapade skådespelare {ActorId}", result.Id);

    return CreatedAtAction(
      nameof(GetActor),
      new { id = result.Id },
      result);
  }

  /// <summary>
  /// Uppdaterar informationen för en befintlig skådespelare.
  /// </summary>
  /// <param name="id">ID för skådespelaren som ska uppdateras.</param>
  /// <param name="dto">Skådespelarens nya namn och födelseår.</param>
  /// <returns>204 om uppdateringen lyckades, annars 404 om skådespelaren inte hittades.</returns>
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateActor(Guid id, UpdateActorDto dto)
  {
    await _service.ActorService.UpdateActorAsync(id, dto);

    _logger.LogInformation("Uppdaterade skådespelare {ActorId}", id);

    return NoContent();
  }

  /// <summary>
  /// Tar bort en skådespelare baserat på dess ID.
  /// </summary>
  /// <param name="id">ID för skådespelaren som ska tas bort.</param>
  /// <returns>204 om skådespelaren togs bort, annars 404 om den inte hittades.</returns>
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteActor(Guid id)
  {
    await _service.ActorService.DeleteActorAsync(id);

    _logger.LogInformation("Tog bort skådespelare {ActorId}", id);

    return NoContent();
  }

  /// <summary>
  /// Hämtar alla skådespelare som är kopplade till en specifik film,
  /// inklusive deras roller i filmen.
  /// </summary>
  /// <param name="movieId">ID för filmen vars skådespelare ska hämtas.</param>
  /// <returns>En lista med filmens skådespelare och deras roller.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movies/{movieId:guid}/actors")]
  public async Task<ActionResult<IEnumerable<MovieActorDto>>> GetActorsByMovie(Guid movieId)
  {
    _logger.LogInformation("Hämtar skådespelare för film {MovieId}", movieId);

    var result = await _service.ActorService.GetActorsByMovieAsync(movieId);

    return Ok(result);
  }

  /// <summary>
  /// Kopplar en befintlig skådespelare till en film och anger skådespelarens roll.
  /// </summary>
  /// <param name="movieId">ID för filmen som skådespelaren ska kopplas till.</param>
  /// <param name="actorId">ID för skådespelaren som ska läggas till.</param>
  /// <param name="dto">Information om skådespelarens roll i filmen.</param>
  /// <returns>Den skapade kopplingen mellan filmen och skådespelaren.</returns>
  [HttpPost("~/api/v{version:apiVersion}/movies/{movieId:guid}/actors/{actorId:guid}")]
  public async Task<ActionResult<MovieActorDto>> AddActorToMovie(Guid movieId, Guid actorId, CreateMovieActorDto dto)
  {
    var result = await _service.ActorService.AddActorToMovieAsync(movieId, actorId, dto);

    _logger.LogInformation("Kopplade skådespelare {ActorId} till film {MovieId} (koppling {MovieActorId})", actorId, movieId, result.Id);

    return CreatedAtAction(
    nameof(GetMovieActorById),
    new { id = result.Id },
    result);
  }

  /// <summary>
  /// Hämtar en actor med role utifrån film_id och actor_id.
  /// </summary>
  /// <param name="id">ID för kopplingen mellan film och skådespelare.</param>
  /// <returns>Actor dto med role.</returns>
  [HttpGet("~/api/v{version:apiVersion}/movie-actors/{id:guid}")]
  public async Task<ActionResult<MovieActorDto>> GetMovieActorById(Guid id)
  {
    _logger.LogInformation("Hämtar filmroll {MovieActorId}", id);

    var result = await _service.ActorService.GetMovieActorAsync(id);

    return Ok(result);
  }
}