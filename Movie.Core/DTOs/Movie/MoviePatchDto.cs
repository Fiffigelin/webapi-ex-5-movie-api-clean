using System;
using System.ComponentModel.DataAnnotations;
using Movie.Core.Validators;

namespace Movie.Core.DTOs.Movie;

public class MoviePatchDto
{
  public string? Title { get; set; }

  [Range(1900, 2100)]
  public int? Year { get; set; }

  [ValidMovieDuration]
  public TimeSpan? Duration { get; set; }

  public MovieDetailsPatchDto? Details { get; set; }
}

public class MovieDetailsPatchDto
{
  [StringLength(1000, MinimumLength = 3)]
  public string? Synopsis { get; set; }

  [StringLength(100, MinimumLength = 3)]
  public string? Language { get; set; }

  [Range(0, int.MaxValue)]
  public int? Budget { get; set; }
}