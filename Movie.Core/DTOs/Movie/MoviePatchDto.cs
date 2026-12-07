using System;
using System.ComponentModel.DataAnnotations;
using Movie.Core.Validators;

namespace Movie.Core.DTOs.Movie;

public class MoviePatchDto
{
  public Guid Id { get; set; }

  [Required]
  [StringLength(100, MinimumLength = 1)]
  public required string Title { get; set; }

  [Required]
  [Range(1900, 2100)]
  public required int Year { get; set; }

  [Required]
  [ValidMovieDuration]
  public required TimeSpan Duration { get; set; }

  [Required]
  public MovieDetailsPatchDto? Details { get; set; }
}

public class MovieDetailsPatchDto
{
  public Guid Id { get; set; }
  [StringLength(1000, MinimumLength = 3)]
  public required string Synopsis { get; set; }

  [StringLength(100, MinimumLength = 3)]
  public required string Language { get; set; }

  public int? Budget { get; set; } = 0;
}