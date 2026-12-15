using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movie.Core.Exceptions;

namespace MovieApi.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
  private readonly ILogger<GlobalExceptionHandler> _logger;

  public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
  {
    _logger = logger;
  }
  public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
  {
    var (status, title) = ex switch
    {
      NotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
      ConflictException => (StatusCodes.Status409Conflict, "Conflict"),
      BadRequestException => (StatusCodes.Status400BadRequest, "Bad Request"),
      _ => (0, "")
    };

    if (status == 0)
    {
      // Error-nivå
      _logger.LogError(ex, "Ohanterat fel vid {Method} {Path}",
        context.Request.Method, context.Request.Path);
      return false;
    }

    // Warning-nivå
    _logger.LogWarning("{Status} {Title} vid {Method} {Path}: {Message}",
      status, title, context.Request.Method, context.Request.Path, ex.Message);

    var problem = new ProblemDetails
    {
      Status = status,
      Title = title,
      Detail = ex.Message,
      Instance = context.Request.Path
    };

    context.Response.StatusCode = status;
    await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: ct);
    return true;
  }
}