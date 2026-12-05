using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs.Movie;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.Models;
using Movie.Core.ViewModels;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
  private readonly IUnitOfWork _unitOfWork;

  public MoviesController(IUnitOfWork unitOfWork)
  {
    _unitOfWork = unitOfWork;
  }

  /// <summary>
  /// Hämtar alla filmer. Filmerna kan filtreras efter genre, årtal och skådespelare.
  /// </summary>
  /// <param name="genre">Filtrera filmer efter genre.</param>
  /// <param name="year">Filtrera filmer efter premiärår.</param>
  /// <param name="actor">Filtrera filmer efter skådespelarens namn.</param>
  /// <returns>En lista med filmer som matchar angivna filter.</returns>
  [HttpGet]
  public async Task<ActionResult<IEnumerable<MovieDto>>> GetFilteredMovies(
    [FromQuery] string? genre,
    [FromQuery] int? year,
    [FromQuery] string? actor)
  {
    var data = await _unitOfWork.MovieRepository.FetchAsync(genre, year, actor);

    var result = data
        .Select(MapEntityToDto)
        .ToList();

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
    var data = await _unitOfWork.MovieRepository.FetchByIdAsync(id);

    if (data == null)
    {
      return NotFound();
    }

    return Ok(MapEntityToDto(data));
  }

  /// <summary>
  /// Skapar en ny film med grundläggande information.
  /// </summary>
  /// <param name="dto">Filmens titel, premiärår och speltid.</param>
  /// <returns>Den skapade filmen.</returns>
  [HttpPost]
  [HttpPost]
  public async Task<ActionResult<MovieDto>> CreateMovie(CreateMovieDto dto)
  {
    var data = MapDtoToEntity(dto);

    _unitOfWork.MovieRepository.Add(data);
    await _unitOfWork.CompleteAsync();

    var result = MapEntityToDto(data);

    return CreatedAtAction(
        nameof(GetMovie),
        new { id = data.Id },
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
    var data = await _unitOfWork.MovieRepository.FetchByIdAsync(id, trackChanges: true);

    if (data == null)
    {
      return NotFound();
    }

    if (id != data.Id)
    {
      return BadRequest();
    }

    data.Title = dto.Title;
    data.Year = dto.Year;
    data.Duration = dto.Duration;

    _unitOfWork.MovieRepository.Update(data);
    await _unitOfWork.CompleteAsync();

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
    var data = await _unitOfWork.MovieRepository.FetchByIdAsync(id, trackChanges: true);

    if (data == null)
    {
      return NotFound();
    }

    _unitOfWork.MovieRepository.Remove(data);
    await _unitOfWork.CompleteAsync();

    return NoContent();
  }

  /// <summary>
  /// Hämtar detaljerad information om en film baserat på filmens ID.
  /// </summary>
  /// <param name="id">ID för filmen vars detaljer ska hämtas.</param>
  /// <returns>Filmens synopsis, språk och budget.</returns>
  [HttpGet("~/api/movies/{id}/moviedetails")]
  public async Task<ActionResult<MovieDetailsDto>> GetMovieDetailByMovie(Guid id)
  {
    var data = await _unitOfWork.MovieDetailsRepository.FetchByMovieIdAsync(id);

    if (data is null)
    {
      return NotFound();
    }

    var result = new MovieDetailsDto()
    {
      Id = data.Id,
      Synopsis = data.Synopsis,
      Language = data.Language,
      Budget = data.Budget
    };

    return Ok(result);
  }

  /// <summary>
  /// Hämtar alla kompletta filmer med filmdetaljer, genrer, skådespelare och recensioner.
  /// Endast filmer med minst en skådespelare och tillhörande filmdetaljer inkluderas.
  /// </summary>
  /// <returns>En lista med kompletta filmer och tillhörande information.</returns>
  [HttpGet("~/api/movies-view")]
  public async Task<ActionResult<IEnumerable<MovieViewModel>>> GetMoviesViewModel()
  {
    var data = await _unitOfWork.MovieRepository.FetchViewModelsAsync();

    if (data is null)
    {
      return NotFound();
    }

    return Ok(data);
  }

  /// <summary>
  /// Hämtar en komplett film baserat på dess ID, inklusive filmdetaljer, genrer,
  /// skådespelare och recensioner.
  /// </summary>
  /// <param name="id">ID för filmen som ska hämtas.</param>
  /// <returns>Filmen med tillhörande information.</returns>
  [HttpGet("~/api/movies-view/{id}")]
  public async Task<ActionResult<MovieViewModel>> GetMovieViewModel(Guid id)
  {
    var data = await _unitOfWork.MovieRepository.FetchViewModelByIdAsync(id);

    if (data == null)
    {
      return NotFound();
    }

    return Ok(data);
  }

  private static MovieDto MapEntityToDto(MovieModel movie)
  {
    return new MovieDto()
    {
      Id = movie.Id,
      Title = movie.Title,
      Year = movie.Year,
      Duration = movie.Duration
    };
  }

  private static MovieModel MapDtoToEntity(CreateMovieDto dto)
  {
    return new MovieModel()
    {
      Id = Guid.NewGuid(),
      Title = dto.Title,
      Year = dto.Year,
      Duration = dto.Duration
    };
  }
}
