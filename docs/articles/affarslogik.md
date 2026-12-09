# Affärslogik

Affärsreglerna ligger i tjänstelagret (`Movie.Services`). Tjänsterna använder
`IUnitOfWork` för dataåtkomst och kastar undantag när en regel bryts.
Se [API-referensen](../api/index.md) för tjänsterna i detalj.

## Tjänster

| Tjänst | Ansvar |
|---|---|
| `MovieService` | Filmer: filtrering, skapa, uppdatera, ta bort och JSON Patch av film + detaljer. |
| `ActorService` | Skådespelare och koppling mellan film och skådespelare. |
| `GenreService` | Genrer och koppling mellan film och genre. |
| `MovieDetailService` | Filmdetaljer. |
| `ReviewService` | Recensioner. |
| `ServiceManager` | Samlar tjänsterna (`IServiceManager`). |
| `Mappers` | Statiska mappningsklasser mellan entiteter och DTO:er. |

## Affärsregler

| Område | Regel | Felkod |
|---|---|---|
| Film | Titeln måste vara unik. Vid uppdatering får filmen behålla sin egen titel. | 409 |
| Film | Äldre filmer (utgivna för minst 20 år sedan) visar högst 5 recensioner i vyn. Övriga visar upp till 10. | – |
| Film | Längden måste vara större än 0 och högst 6 timmar. | 400 |
| Filmdetaljer | En film kan bara ha en detaljpost. | 409 |
| Filmdetaljer | Budgeten får inte vara negativ. | 400 |
| Film + genre | En film med genren *Documentary* får inte ha en budget över 1 000 000. | 400 |
| Skådespelare | Födelseåret får inte ligga i framtiden. | 400 |
| Skådespelare | En skådespelare kan bara kopplas en gång till samma film. | 409 |
| Skådespelare | En dokumentärfilm (*Documentary*) får inte ha fler än 10 skådespelare. | 400 |
| Genre | Genrenamn måste vara unika. | 409 |
| Genre | En genre kan bara kopplas en gång till samma film. | 409 |
| Recension | Betyget måste vara mellan 1 och 5. | 400 / databas |
| Alla | Saknad film, skådespelare, genre, detalj eller recension ger 404. | 404 |

## Felhantering

Tjänsterna kastar `NotFoundException`, `ConflictException` eller `BadRequestException`.
`GlobalExceptionHandler` i `Movie.Api` fångar dem och returnerar ett
`ProblemDetails`-svar (`application/problem+json`) med statuskod 404, 409 eller 400.
Okända fel hanteras inte av denna handler.

## JSON Patch

`PATCH /api/v2.0/movies/{id}` (endast API-version 2.0) uppdaterar en film och dess
detaljer tillsammans. Patchen appliceras på ett `MoviePatchDto`, resultatet valideras
och reglerna för unik titel och dokumentärbudget kontrolleras innan något sparas.