using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;
using MovieApi.Middleware;
using Movie.Presentation.Controllers;

namespace MovieApi.Extensions;

public static class ApiExtensions
{
  public static IServiceCollection AddApi(this IServiceCollection services)
  {
    services.AddApiVersioning(options =>
    {
      options.ApiVersionReader = new UrlSegmentApiVersionReader();
      options.ReportApiVersions = true;
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
      options.GroupNameFormat = "'v'VVV";
      options.SubstituteApiVersionInUrl = true;
    });

    services.AddExceptionHandler<GlobalExceptionHandler>();
    services.AddProblemDetails();
    services
      .AddControllers()
      .AddApplicationPart(typeof(MoviesController).Assembly);

    return services;
  }
}