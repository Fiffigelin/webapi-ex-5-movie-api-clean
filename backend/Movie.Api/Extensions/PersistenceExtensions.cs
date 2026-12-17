using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Movie.Core.DomainContracts;
using Movie.Data.Context;
using Movie.Data.Extensions;
using Movie.Data.Repositories;
using Movie.Data.Security;

namespace MovieApi.Extensions;

public static class PersistenceExtensions
{
  public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<MovieDbContext>(options =>
      options
        .UseSqlServer(configuration.GetConnectionString("MovieDbConnection"))
        .UseSeeding((context, _) => MovieDbSeeder.Seed((MovieDbContext)context)));

    services.AddScoped<IActorRepository, ActorRepository>();
    services.AddScoped<IMovieRepository, MovieRepository>();
    services.AddScoped<IMovieDetailsRepository, MovieDetailRepository>();
    services.AddScoped<IGenreRepository, GenreRepository>();
    services.AddScoped<IReviewRepository, ReviewRepository>();
    services.AddScoped<IUserProfileRepository, UserProfileRepository>();
    services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
    services.AddScoped<IPasswordVerifier, PasswordVerifier>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();

    return services;
  }
}
