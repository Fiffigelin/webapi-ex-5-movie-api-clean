using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Movie.Core.DomainContracts;
using Movie.Core.DomainContracts.Auth;
using Movie.Data.Context;
using Movie.Data.Extensions;
using Movie.Data.Repositories;
using Movie.Data.Repositories.Auth;
using Movie.Data.Security;

namespace MovieApi.Extensions;

public static class PersistenceExtensions
{
  public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<MovieDbContext>(options =>
      options
        .UseSqlServer(configuration.GetConnectionString("MovieDbConnection"))
        .UseSeeding((context, _) => MovieApiSeeder.SeedMoviesDb((MovieDbContext)context)));

    services.AddDbContext<AuthDbContext>(options =>
      options.UseSqlServer(configuration.GetConnectionString("AuthDbConnection"))
        .UseSeeding((context, _) => MovieApiSeeder.SeedAuthDb((AuthDbContext)context)));

    services.AddScoped<IActorRepository, ActorRepository>();
    services.AddScoped<IMovieRepository, MovieRepository>();
    services.AddScoped<IMovieDetailsRepository, MovieDetailRepository>();
    services.AddScoped<IGenreRepository, GenreRepository>();
    services.AddScoped<IReviewRepository, ReviewRepository>();
    services.AddScoped<IAuthenticatedRepository, AuthenticatedRepository>();
    services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
    services.AddScoped<IPasswordVerifier, PasswordVerifier>();
    services.AddScoped<IAuthUnitOfWork, AuthUnitOfWork>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();

    return services;
  }
}
