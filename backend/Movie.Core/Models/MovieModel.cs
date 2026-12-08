using System;
using System.Collections.Generic;

namespace Movie.Core.Models;

public class MovieModel
{
  public Guid Id { get; set; }

  public string Title { get; set; } = string.Empty;

  public int Year { get; set; }

  public TimeSpan Duration { get; set; }


  public MovieDetails? MovieDetails { get; set; }

  public ICollection<Review> Reviews { get; set; } = [];

  // kopplingstabeller
  public ICollection<MovieActor> MovieActors { get; set; } = [];

  public ICollection<MovieGenre> MovieGenres { get; set; } = [];
}