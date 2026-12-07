using System;

namespace Movie.Core.Models;

public class Review
{
  public Guid Id { get; set; }

  public string ReviewerName { get; set; } = string.Empty;

  public string Comment { get; set; } = string.Empty;

  public int Rating { get; set; } //begränsning mellan 1-5

  public DateTimeOffset CreatedAt { get; set; } // så man kan hålla koll på när de skapades.

  public Guid MovieId { get; set; }

  // M:1 till Movie
  public MovieModel Movie { get; set; } = null!;
}