using System;
using System.ComponentModel.DataAnnotations;
using Movie.Core.Validators;

namespace Movie.Core.DTOs.Movie;

public class CreateMovieDto
{
  [Required]
  [StringLength(200, MinimumLength = 1)]
  public string Title { get; set; } = string.Empty;

  [Required]
  [Range(1900, 2100)]
  public int Year { get; set; }

  [Required]
  [ValidMovieDuration]
  public TimeSpan Duration { get; set; }

}