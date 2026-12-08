using System;
using System.ComponentModel.DataAnnotations;
using Movie.Core.Validators;

public class MoviePatchDto
{
  [Required]
  [StringLength(200, MinimumLength = 1)]
  public string? Title { get; set; }

  [Required]
  [Range(1900, 2100)]
  public int? Year { get; set; }

  [Required]
  [ValidMovieDuration]
  public TimeSpan? Duration { get; set; }

  [Required]
  public MovieDetailsPatchDto? Details { get; set; }
}

public class MovieDetailsPatchDto
{
  [Required]
  [StringLength(1000, MinimumLength = 3)]
  public string? Synopsis { get; set; }

  [Required]
  [StringLength(100, MinimumLength = 3)]
  public string? Language { get; set; }

  [Range(0, int.MaxValue)]
  public int? Budget { get; set; }
}