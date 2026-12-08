using System.Text.Json;
using Movie.Core.Paging;

namespace BlazorWebAppMovies.Services;

public class MovieApiClient(HttpClient http)
{
  public async Task<PagedResult<T>> GetPageAsync<T>(string url, int page = 1, int size = 10) =>
    await http.GetFromJsonAsync<PagedResult<T>>($"{url}?page={page}&pageSize={size}") ?? new();

  // Returnerar null om det gick bra, annars ett felmeddelande
  public async Task<string?> SendAsync(HttpMethod method, string url, object? body = null)
  {
    try
    {
      using var request = new HttpRequestMessage(method, url);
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
