# API-referens

Här finns alla klasser, gränssnitt och metoder, genererade från källkoden.
Använd menyn till vänster för att bläddra bland namnrymderna.

## Movie.Core (modeller, DTO:er, kontrakt)

| Namnrymd | Innehåll |
|---|---|
| <xref:Movie.Core.Models> | Entiteter (`MovieModel`, `Actor`, `Genre`, `Review` m.fl.) |
| <xref:Movie.Core.DTOs.Movie> | DTO:er för filmer |
| <xref:Movie.Core.DTOs.MovieDetail> | DTO:er för filmdetaljer |
| <xref:Movie.Core.DTOs.Actor> | DTO:er för skådespelare |
| <xref:Movie.Core.DTOs.Genre> | DTO:er för genrer |
| <xref:Movie.Core.DTOs.Review> | DTO:er för recensioner |
| <xref:Movie.Core.ViewModels> | ViewModels |
| <xref:Movie.Core.DomainContracts> | Repository-gränssnitt och `IUnitOfWork` |
| <xref:Movie.Core.Paging> | `PagedResult<T>` och `PagingParameters` |
| <xref:Movie.Core.Validators> | Egna valideringsattribut |
| <xref:Movie.Core.Exceptions> | Undantag som tjänsterna kastar |

## Övriga projekt

| Namnrymd | Innehåll |
|---|---|
| <xref:Movie.Contracts> | Tjänstegränssnitt (`IMovieService` m.fl.) |
| <xref:Movie.Services> | Tjänster med affärslogik |
| <xref:Movie.Services.Mappers> | Mappning mellan entiteter och DTO:er |
| <xref:Movie.Data.Context> | `MovieDbContext` |
| <xref:Movie.Data.Repositories> | Repositories och Unit of Work |
| <xref:Movie.Data.Extensions> | Seeding och paging-hjälpmetoder |
| <xref:Movie.Presentation.Controllers> | Controllers |
| <xref:MovieApi.Extensions> | Konfiguration (DI, Swagger, versionering) |
| <xref:MovieApi.Middleware> | Global felhantering |