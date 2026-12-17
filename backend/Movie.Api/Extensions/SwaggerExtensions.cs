using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Movie.Presentation.Controllers;

namespace MovieApi.Extensions;

public static class SwaggerExtensions
{
  private static readonly string[] Versions = ["v1", "v2"];

  public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
  {
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(options =>
    {
      foreach (var version in Versions)
        options.SwaggerDoc(version, new OpenApiInfo { Title = "Movie API", Version = version });

      options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
      {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Klistra in din token (utan ordet Bearer)."
      });

      options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
      {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
      });

      options.DocInclusionPredicate((documentName, api) => api.GroupName == documentName);

      // Visar XML-kommentarerna från controllers i Swagger
      var xmlFile = $"{typeof(MoviesController).Assembly.GetName().Name}.xml";
      var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);


      if (File.Exists(xmlPath))
      {
        options.IncludeXmlComments(xmlPath);
      }
    });

    return services;
  }

  public static WebApplication UseSwaggerDocumentation(this WebApplication app)
  {
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
      foreach (var version in Versions)
        options.SwaggerEndpoint($"/swagger/{version}/swagger.json", $"Movie API {version}");
    });

    return app;
  }
}
