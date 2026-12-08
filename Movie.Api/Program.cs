using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Movie.Presentation.Controllers;
using Microsoft.Extensions.Hosting;
using Movie.Api.Middleware;
using Movie.Contracts;
using Movie.Core.DomainContracts;
using Movie.Data.Context;
using Movie.Data.Extensions;
using Movie.Data.Repositories;
using Movie.Services;
using Asp.Versioning;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiVersioning(options =>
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

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(MoviesController).Assembly);

builder.Services.AddScoped<IActorRepository, ActorRepository>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IMovieDetailsRepository, MovieDetailRepository>();
builder.Services.AddScoped<IGenreRepository, GenreRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IActorService, ActorService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IMovieDetailService, MovieDetailService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IServiceManager, ServiceManager>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Movie API",
        Version = "v1"
    });

    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "Movie API",
        Version = "v2"
    });

    options.DocInclusionPredicate((documentName, apiDescription) =>
        apiDescription.GroupName == documentName);
});

builder.Services.AddDbContext<MovieDbContext>(options =>
    options
        .UseSqlServer(
            builder.Configuration.GetConnectionString("MovieDbConnection"))
        .UseSeeding((context, _) =>
            MovieDbSeeder.Seed((MovieDbContext)context)));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.ConfigObject.Urls = new[]
        {
        new Swashbuckle.AspNetCore.SwaggerUI.UrlDescriptor
        {
            Name = "Movie API v1",
            Url = "/swagger/v1/swagger.json"
        },
        new Swashbuckle.AspNetCore.SwaggerUI.UrlDescriptor
        {
            Name = "Movie API v2",
            Url = "/swagger/v2/swagger.json"
        }
        };

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();