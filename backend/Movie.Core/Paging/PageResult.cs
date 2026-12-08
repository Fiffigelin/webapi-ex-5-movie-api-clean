using System;
using System.Collections.Generic;
using System.Linq;

namespace Movie.Core.Paging;

public class PagedResult<T>
{
  public IReadOnlyList<T> Items { get; init; } = [];
  public int TotalItems { get; init; }
  public int CurrentPage { get; init; }
  public int PageSize { get; init; }
  public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);

  // Behåller metadatan men byter innehåll, t.ex. entitet -> DTO
  public PagedResult<TOut> Map<TOut>(Func<T, TOut> selector) => new()
  {
    Items = [.. Items.Select(selector)],
    TotalItems = TotalItems,
    CurrentPage = CurrentPage,
    PageSize = PageSize
  };
}