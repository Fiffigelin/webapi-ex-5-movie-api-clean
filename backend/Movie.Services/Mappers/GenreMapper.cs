using Movie.Core.DTOs.Genre;
using Movie.Core.Models;

namespace Movie.Services.Mappers;

public static class GenreMapper
{
  public static GenreDto ToDto(Genre genre) => new()
  {
    Id = genre.Id,
    Name = genre.Name
  };


  public static Genre ToEntity(string name, Guid? id = null) => new()
  {
    Id = id ?? Guid.NewGuid(),
    Name = name
  };
}