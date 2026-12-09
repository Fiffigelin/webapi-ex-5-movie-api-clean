# API-endpoints

Alla endpoints är versionerade: `api/v{version}/...`, där version är `1.0` eller `2.0`.
Endpointen för JSON Patch finns endast i version 2.0. Interaktiv dokumentation
finns i Swagger när API:t körs.

## Filmer (`MoviesController`)

| Metod | Sökväg | Beskrivning |
|---|---|---|
| GET | `/movies` | Lista filmer (filtrering på genre, år och skådespelare, med paging) |
| GET | `/movies/{id}` | Hämta en film |
| POST | `/movies` | Skapa film |
| PUT | `/movies/{id}` | Uppdatera film |
| PATCH | `/movies/{id}` | JSON Patch av film och detaljer (endast v2.0) |
| DELETE | `/movies/{id}` | Ta bort film |
| GET | `/movies/{id}/moviedetails` | Hämta filmens detaljer |
| GET | `/movies-view` | Lista filmer som ViewModel (med paging) |
| GET | `/movies-view/{id}` | Hämta en film som ViewModel |

## Skådespelare (`ActorsController`)

| Metod | Sökväg | Beskrivning |
|---|---|---|
| GET / POST | `/actors` | Lista / skapa |
| GET / PUT / DELETE | `/actors/{id}` | Hämta / uppdatera / ta bort |
| GET | `/movies/{movieId}/actors` | Skådespelare i en film |
| POST | `/movies/{movieId}/actors/{actorId}` | Koppla skådespelare till film |
| GET | `/movie-actors/{id}` | Hämta en koppling |

## Genrer (`GenreController`)

| Metod | Sökväg | Beskrivning |
|---|---|---|
| GET / POST | `/genre` | Lista / skapa |
| GET / PUT / DELETE | `/genre/{id}` | Hämta / uppdatera / ta bort |
| GET | `/movies/{id}/genre` | Genrer för en film |
| POST | `/movie/{movieId}/genre/{genreId}` | Koppla genre till film |

## Filmdetaljer (`MovieDetailsController`)

| Metod | Sökväg | Beskrivning |
|---|---|---|
| GET | `/moviedetails` | Lista |
| GET / PUT / DELETE | `/moviedetails/{id}` | Hämta / uppdatera / ta bort |
| POST | `/movies/{movieId}/moviedetails` | Skapa detaljer för en film |

## Recensioner (`ReviewsController`)

| Metod | Sökväg | Beskrivning |
|---|---|---|
| GET | `/reviews` | Lista |
| GET / PUT / DELETE | `/reviews/{id}` | Hämta / uppdatera / ta bort |
| GET / POST | `/movies/{id}/reviews` | Recensioner för en film / skapa recension |

## Felsvar

Fel returneras som `ProblemDetails` med statuskod 400, 404 eller 409.
Se [Affärslogik](affarslogik.md).