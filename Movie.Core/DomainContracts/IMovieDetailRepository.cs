using System;
using System.Threading.Tasks;
using Movie.Core.Models;

namespace Movie.Core.DomainContracts;

public interface IMovieDetailsRepository
{
  Task<MovieDetails?> FetchByMovieIdAsync(Guid movieId);
}