using System.Net.Http.Headers;

namespace BlazorWebAppMovies.Services;

public class BearerTokenHandler(IHttpContextAccessor accessor) : DelegatingHandler
{
  protected override Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request, CancellationToken ct)
  {
    var token = accessor.HttpContext?.User.FindFirst("access_token")?.Value;
    if (token is not null)
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

    return base.SendAsync(request, ct);
  }
}