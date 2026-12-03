using System;

namespace Movie.Core.Models;

//kopplingstabell
public class MovieGenre
{
  public Guid MovieId { get; set; }

  public Guid GenreId { get; set; }

  public MovieModel Movie { get; set; } = null!;

  public Genre Genre { get; set; } = null!;
}