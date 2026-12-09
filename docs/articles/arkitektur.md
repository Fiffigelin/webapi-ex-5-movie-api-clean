# Arkitektur
 
Lösningen är uppdelad i flera projekt med tydliga ansvarsområden (Clean Architecture).
Beroendena pekar inåt mot `Movie.Core`.
 
| Projekt | Ansvar |
|---|---|
| `Movie.Core` | Modeller (entiteter), DTO:er, ViewModels, paging, undantag, valideringsattribut och repository-gränssnitt (`DomainContracts`). |
| `Movie.Contracts` | Gränssnitt för tjänstelagret (`IMovieService`, `IActorService`, `IGenreService`, `IMovieDetailService`, `IReviewService`, `IServiceManager`). |
| `Movie.Data` | EF Core: `MovieDbContext`, repositories, Unit of Work, migrations och seeding. |
| `Movie.Services` | Affärslogik, tjänsteimplementationer och mappning mellan entiteter och DTO:er. |
| `Movie.Presentation` | Controllers (HTTP-lagret). |
| `Movie.Api` | Startprojekt: `Program.cs`, dependency injection, Swagger, API-versionering och global felhantering. |
| `Movie.Services.Tests` | Enhetstester av tjänstelagret (xUnit och Moq). |
| `BlazorWebAppMovies` | Frontend som anropar API:t via HTTP. |
 
## Beroenden mellan projekten
 
```mermaid
flowchart TD
    Api[Movie.Api] --> Presentation[Movie.Presentation]
    Api --> Services[Movie.Services]
    Api --> Data[Movie.Data]
    Presentation --> Contracts[Movie.Contracts]
    Services --> Contracts
    Services --> Core[Movie.Core]
    Data --> Core
    Contracts --> Core
```
 
## Flöde för ett anrop
 
1. En **controller** i `Movie.Presentation` tar emot HTTP-anropet.
2. Controllern anropar en tjänst via ett gränssnitt från `Movie.Contracts`.
3. **Tjänsten** i `Movie.Services` tillämpar affärsregler och använder `IUnitOfWork`.
4. **Repositories** i `Movie.Data` hämtar och sparar data med EF Core.
5. Tjänsten mappar entiteter till DTO:er, och controllern returnerar svaret.
6. Om något går fel kastas ett undantag som `GlobalExceptionHandler` i `Movie.Api` översätter till ett `ProblemDetails`-svar.
 