using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Movie.Core.DTOs.Auth;
using Movie.Core.Paging;

namespace BlazorWebAppMovies.Services;

public class MovieApiClient(HttpClient http, AuthenticationStateProvider auth)
{
  // Skapar en request och lägger på Bearer-token från den inloggades cookie-claim
  private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string url)
  {
    var request = new HttpRequestMessage(method, url);

    var state = await auth.GetAuthenticationStateAsync();
    var token = state.User.FindFirst("access_token")?.Value;
    if (token is not null)
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

    return request;
  }

  public async Task<PagedResult<T>> GetPageAsync<T>(string url, int page = 1, int size = 10)
  {
    using var request = await CreateRequestAsync(HttpMethod.Get, $"{url}?page={page}&pageSize={size}");
    using var response = await http.SendAsync(request);
    response.EnsureSuccessStatusCode();   // kastar HttpRequestException, som GetFromJsonAsync gjorde

    return await response.Content.ReadFromJsonAsync<PagedResult<T>>() ?? new();
  }

  public async Task<(TokenDto? Token, string? Error)> LoginAsync(LoginDto dto)
  {
    try
    {
      using var response = await http.PostAsJsonAsync("/api/v2/auth/login", dto);
      if (response.StatusCode == HttpStatusCode.Unauthorized) return (null, "Fel e-post eller lösenord.");
      if (!response.IsSuccessStatusCode) return (null, $"Inloggningen misslyckades ({(int)response.StatusCode}).");

      return (await response.Content.ReadFromJsonAsync<TokenDto>(), null);
    }
    catch (HttpRequestException)
    {
      return (null, "Kunde inte nå API:et. Kontrollera att det är igång.");
    }
  }

  public async Task<(AdminProfileDto? Profile, string? Error)> GetProfileAsync(string token)
  {
    try
    {
      using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v2/auth/profile");
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
      using var response = await http.SendAsync(request);
      if (!response.IsSuccessStatusCode) return (null, $"Kunde inte hämta profilen ({(int)response.StatusCode}).");

      return (await response.Content.ReadFromJsonAsync<AdminProfileDto>(), null);
    }
    catch (HttpRequestException)
    {
      return (null, "Kunde inte nå API:et.");
    }
  }

  // Returnerar null om det gick bra, annars ett felmeddelande
  public async Task<string?> SendAsync(HttpMethod method, string url, object? body = null)
  {
    try
    {
      using var request = await CreateRequestAsync(method, url);
      if (body is not null) request.Content = JsonContent.Create(body, body.GetType());
      using var response = await http.SendAsync(request);
      if (response.IsSuccessStatusCode) return null;

      var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
      if (problem.TryGetProperty("detail", out var detail)) return detail.GetString();
      if (problem.TryGetProperty("errors", out var errors)) return errors.ToString();
      return $"Fel {(int)response.StatusCode}";
    }
    catch (Exception ex) when (ex is HttpRequestException or JsonException)
    {
      return $"Anropet misslyckades: {ex.Message}";
    }
  }
}