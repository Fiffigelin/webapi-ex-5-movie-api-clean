using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Movie.Core.DTOs.Actor;
using Movie.Core.DTOs.MovieDetail;
using Movie.Core.DTOs.Review;
using Movie.Core.Validators;

namespace Movie.Core.ViewModels;

public class MovieViewModel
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
  public required MovieDetailsDto Details { get; set; }

  [Required]
  public required IEnumerable<string> Genres { get; set; } = [];

  [Required]
  public required IEnumerable<MovieActorDto> Actors { get; set; } = [];

  [Required]
  public required IEnumerable<ReviewDto> Reviews { get; set; } = [];
}