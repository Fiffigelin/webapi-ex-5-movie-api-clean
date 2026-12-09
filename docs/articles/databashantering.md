# Databashantering

Databasen hanteras med **Entity Framework Core (Code First)** mot SQL Server.
All dataåtkomst ligger i projektet `Movie.Data`.

## Komponenter

| Komponent | Beskrivning |
|---|---|
| `MovieDbContext` | EF Core-kontexten. Här konfigureras relationer, index och begränsningar. |
| Repositories | `MovieRepository`, `ActorRepository`, `GenreRepository`, `MovieDetailRepository`, `ReviewRepository`. Gränssnitten finns i `Movie.Core.DomainContracts`. |
| `UnitOfWorkRepository` | Implementerar `IUnitOfWork`. Samlar alla repositories och sparar ändringar med `CompleteAsync()`. |
| `QuerablePagingExtensions` | Hjälpmetoder för sidindelning av frågor. |
| `MovieDbSeeder` | Fyller databasen med testdata. |
| Migrations | Versionerade databasändringar i mappen `Migrations`. |

## Tabeller

`Movies`, `MovieDetails`, `Reviews`, `Actors`, `Genres`, `MovieActors`, `MovieGenres`.

## Regler som databasen själv upprätthåller

- Filmtitlar är unika (unikt index).
- Genrenamn är unika (unikt index).
- En skådespelare kan bara förekomma en gång per film (unikt index på `MovieId` + `ActorId`).
- Betyg i `Reviews` måste vara mellan 1 och 5 (check constraint `Ok_Review_Range`).
- `Review.CreatedAt` sätts automatiskt av SQL Server (`SYSUTCDATETIME()`).
- `MovieGenres` har sammansatt primärnyckel (`MovieId`, `GenreId`).

## Skapa eller uppdatera databasen

Kör från lösningens rotmapp:

```bash
dotnet ef database update \
  --project backend/Movie.Data/Movie.Data.csproj \
  --startup-project backend/Movie.Api/MovieApi.csproj
```

Anslutningssträngen `MovieDbConnection` finns i `appsettings.json` i `Movie.Api`.