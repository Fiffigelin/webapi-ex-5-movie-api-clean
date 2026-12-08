using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Paging;

namespace Movie.Data.Extensions;

/// <summary>
/// Extension-metoder för sidindelning (paging) av EF Core-frågor.
/// Gör att alla repositories kan dela upp ett resultat i sidor på samma sätt
/// utan att upprepa logiken för Skip, Take och räkning av totalt antal.
/// </summary>
internal static class QueryablePagingExtensions
{
  /// <summary>
  /// Kör frågan mot databasen och returnerar bara den begärda sidan tillsammans
  /// med metadata (totalt antal objekt, aktuell sida och sidstorlek).
  /// </summary>

  public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
    this IQueryable<T> query, PagingParameters paging)
  {
    var total = await query.CountAsync();

    var items = await query
      .Skip((paging.Page - 1) * paging.PageSize)
      .Take(paging.PageSize)
      .ToListAsync();

    return new PagedResult<T>
    {
      Items = items,
      TotalItems = total,
      CurrentPage = paging.Page,
      PageSize = paging.PageSize
    };
  }
}