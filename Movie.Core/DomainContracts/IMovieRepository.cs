using System;
using System.Threading.Tasks;

namespace Movie.Core.DomainContracts;

public interface IMovieRepository
{
  Task<bool> ExistsAsync(Guid id);
}