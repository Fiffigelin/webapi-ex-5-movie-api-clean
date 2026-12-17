using Microsoft.Extensions.DependencyInjection;
using Movie.Contracts;
using Movie.Services;

namespace MovieApi.Extensions;

public static class ApplicationServiceExtensions
{
  public static IServiceCollection AddApplicationServices(this IServiceCollection services)
  {
    services.AddScoped<IActorService, ActorService>();
    services.AddScoped<IMovieService, MovieService>();
    services.AddScoped<IMovieDetailService, MovieDetailService>();
    services.AddScoped<IGenreService, GenreService>();
    services.AddScoped<IReviewService, ReviewService>();
    services.AddScoped<IAuthService, AuthService>();
    services.AddScoped<IServiceManager, ServiceManager>();

    return services;
  }
}
