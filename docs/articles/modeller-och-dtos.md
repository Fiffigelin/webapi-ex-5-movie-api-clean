# Modeller, entiteter och DTO:er

Alla modeller och DTO:er finns i `Movie.Core`. Detaljerad referens finns under
[API-referensen](../api/index.md).

## Entiteter (`Movie.Core.Models`)

| Entitet | Beskrivning |
|---|---|
| `MovieModel` | En film: titel, år och längd. Har valfria `MovieDetails`, flera `Reviews`, samt kopplingar till skådespelare och genrer. |
| `MovieDetails` | Fördjupad information om en film: synopsis, språk och budget. Valfri (1:0..1). |
| `Review` | Recension med recensent, kommentar, betyg (1–5) och skapad-tid. |
| `Actor` | Skådespelare med namn och valfritt födelseår. |
| `Genre` | Genre med namn. |
| `MovieActor` | Kopplingsentitet mellan film och skådespelare, med rollnamn. |
| `MovieGenre` | Kopplingsentitet mellan film och genre. |

## Relationer

| Relation | Typ |
|---|---|
| Film – MovieDetails | 1 : 0..1 |
| Film – Review | 1 : N |
| Film – Actor | N : M via `MovieActor` |
| Film – Genre | N : M via `MovieGenre` |

## DTO:er (`Movie.Core.DTOs`)

DTO:erna är grupperade per område och används för indata och utdata i API:t, så att entiteterna aldrig exponeras direkt.

| Område | Namnrymd | Typer |
|---|---|---|
| Filmer | `DTOs.Movie` | `MovieDto`, `CreateMovieDto`, `UpdateMovieDto`, `MoviePatchDto`, `MovieDetailsPatchDto` |
| Filmdetaljer | `DTOs.MovieDetail` | `MovieDetailsDto`, `CreateMovieDetailsDto`, `UpdateMovieDetailsDto` |
| Skådespelare | `DTOs.Actor` | `ActorDto`, `CreateActorDto`, `UpdateActorDto`, `MovieActorDto`, `CreateMovieActorDto`, `UpdateMovieActorDto` |
| Genrer | `DTOs.Genre` | `GenreDto`, `CreateGenreDto`, `UpdateGenreDto`, `MovieGenreDto` |
| Recensioner | `DTOs.Review` | `ReviewDto`, `CreateReviewDto`, `UpdateReviewDto` |

## Övriga typer i Movie.Core

- **`MovieViewModel`** (`ViewModels`): sammansatt vy av en film med bland annat recensioner.
- **`PagedResult<T>`** och **`PagingParameters`** (`Paging`): sidindelning. Standardstorlek är 10 och maxstorlek är 100.
- **`ValidMovieDurationAttribute`** (`Validators`): kräver att längden är större än 0 och högst 6 timmar.
- **`NotFoundException`**, **`ConflictException`**, **`BadRequestException`** (`Exceptions`): används av tjänstelagret för att signalera fel.