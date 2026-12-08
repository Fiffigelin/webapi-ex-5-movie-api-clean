

using System.ComponentModel.DataAnnotations;

namespace Movie.Core.DTOs.Actor;

public class UpdateActorDto
{
  [Required]
  [StringLength(100, MinimumLength = 1)]
  public required string Name { get; set; }

  [Range(1900, 2100)]
  public int? BirthYear { get; set; }
}