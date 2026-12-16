using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using MovieApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
  .AddApi()
  .AddSwaggerDocumentation()
  .AddJwtAuthentication(builder.Configuration)
  .AddPersistence(builder.Configuration)
  .AddApplicationServices();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
  app.UseSwaggerDocumentation();

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseAuthorization();
app.MapControllers();

app.Run();
