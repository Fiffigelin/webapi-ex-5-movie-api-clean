# Movie API utifrån Clean Architecture och Versionshantering

## 1. Projektbeskrivning

Movie API är ett ASP.NET Core Web API utvecklat i C# och .NET 10. API:t hanterar information om filmer, skådespelare, genrer, filmdetaljer och recensioner.

Projektet använder Entity Framework Core (EF Core) tillsammans med SQL Server. Databasen hanteras enligt **Code First**, vilket innebär att databasens struktur definieras med C#-modeller och uppdateras genom EF Core Migrations.

Lösningen består av ett backend-API och en Blazor-baserad frontend.

### Tekniker

- C# och .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- EF Core Migrations
- Swagger / OpenAPI
- API-versionering
- Blazor Web App
- xUnit (tester)
- JWT & Identity

## 2. Lösningens struktur

Projektet är uppdelat i flera projekt med separata ansvarsområden för att skapa en tydlig lagerindelning.

```text
[ROOT]
│
├── backend
│   ├── Movie.Api
│   ├── Movie.Contracts
│   ├── Movie.Core
│   ├── Movie.Data
│   ├── Movie.Presentation
│   ├── Movie.Services
│   │
│   └── tests
│       └── Movie.Services.Tests
│
├── frontend
│   └── BlazorWebAppMovies
│
└── CleanMovieApi.slnx
```

### Backendprojektens ansvarsområden

| Projekt | Ansvar |
|---|---|
| Movie.Api | Startprojekt. Konfiguration, middleware, dependency injection och registrering av applikationens tjänster. |
| Movie.Presentation | Controllers och HTTP-relaterad presentation av API:ets funktionalitet. |
| Movie.Services | Affärslogik, tjänsteimplementationer och mappning mellan modeller och DTO:er. |
| Movie.Contracts | Kontrakt och DTO:er som används för kommunikation mellan API:ets olika delar. |
| Movie.Core | Applikationens centrala modeller och domänlogik. |
| Movie.Data | Databasåtkomst, Entity Framework Core, repositories, Unit of Work och migrations. |
| Movie.Services.Tests | Tester av tjänstelagrets funktionalitet. |

### Frontend

`BlazorWebAppMovies` är en Blazor Web App som kommunicerar med Movie API via HTTP.

Frontendprojektet använder en konfigurerad API-basadress för att anropa backendens endpoints.

JWT har lagts till för att hantera åtkomsten för admin-funktioner som enbart godkänd admin har tillgång till.

![alt text](image.png)

## 3. Databasens struktur

Databasen heter **MovieDb** och består av följande tabeller:

| Tabell | Beskrivning |
|---|---|
| Movies | Grundinformation om filmer |
| MovieDetails | Fördjupad information om en film |
| Reviews | Recensioner av filmer |
| Actors | Skådespelare |
| Genres | Filmgenrer |
| MovieActors | Koppling mellan filmer och skådespelare |
| MovieGenres | Koppling mellan filmer och genrer |

## 4. Relationer och designbeslut

### Movie – MovieDetails (1:1)

En film kan ha noll eller en post med fördjupad information.

MovieDetails är valfri eftersom en film ska kunna skapas innan all fördjupad information finns tillgänglig.

- `Movie.MovieDetails` är nullable.
- `MovieDetails.MovieId` är en obligatorisk foreign key.
- En MovieDetails-post måste tillhöra en film.
- En film kan sakna MovieDetails.

Detta är ett medvetet designbeslut som gör det möjligt att komplettera informationen senare.

### Movie – Review (1:N)

En film kan ha flera recensioner, men varje recension tillhör en film.

- `Movie.Reviews` är en samling.
- `Review.MovieId` är foreign key.
- `Review.Movie` refererar till filmen som recensionen tillhör.

Betyget måste vara mellan 1 och 5.

Recensionerna innehåller även information om recensent, kommentar och datum för sortering.
Jag har valt att inte sätta ett maxtak hur många recensioner en film kan ha men visar enbart 10 som max.

### Movie – Actor (N:M)

En film kan ha flera skådespelare och en skådespelare kan medverka i flera filmer.

Relationen hanteras genom kopplingstabellen `MovieActors`, som innehåller:

- Id
- MovieId
- ActorId
- Role

`Role` anger vilken roll skådespelaren har i filmen.

Jag har valt en egen primärnyckel (`Id`) för kopplingstabellen i stället för en sammansatt primärnyckel med `(MovieId, ActorId)`.

`Det gör det möjligt att registrera flera olika roller för samma skådespelare i en och samma film, exempelvis när en skådespelare spelar flera karaktärer.`
Denna regel gäller inte längre, jag har valt att behålla den egna primärnyckeln ändå.

### Movie – Genre (N:M)

En film kan tillhöra flera genrer och en genre kan användas av flera filmer.

Relationen hanteras genom kopplingstabellen `MovieGenres`, som innehåller:

- MovieId
- GenreId

Tabellen använder en sammansatt primärnyckel: `(MovieId, GenreId)`.

Genre ligger i en separat tabell för att undvika att samma genre behöver skrivas in och lagras på nytt för varje film.
Samt att detta möjliggör ett mer flexibelt UI där användaren kan välja Genre i en dropbox.

### Flödesschema

![Movie API – databasmodell](./movie.drawio.png)

## 5. Kom igång

### Förutsättningar

För att köra projektet behöver du:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server, exempelvis SQL Server Express eller LocalDB
- SQL Server Management Studio (SSMS), eller annat verktyg för att hantera SQL Server
- EF Core CLI-verktyget

Installera EF Core CLI om det inte redan finns installerat:

```bash
dotnet tool install --global dotnet-ef
```

### Anslutningssträng

Anslutningssträngen `MovieDbConnection` finns i API-projektets `appsettings.json`.

Standardinställningen pekar på en lokal SQL Server-instans. Ändra anslutningssträngen så att den passar din egen miljö.

Exempel med LocalDB:

```json
{
  "ConnectionStrings": {
    "MovieDbConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MovieDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Skapa och uppdatera databasen

Projektet använder EF Core Migrations för att skapa och uppdatera databasen.

Kör följande kommando från lösningens rotmapp:

```bash
dotnet ef database update \
  --project backend/Movie.Data/Movie.Data.csproj \
  --startup-project backend/Movie.Api/MovieApi.csproj
```

Kommandot kör befintliga migrations och skapar databasen `MovieDb` om den inte redan finns.

Testdata läggs in av `MovieDbSeeder`, som är registrerad genom EF Cores `UseSeeding` i applikationens konfiguration.

Seedern lägger endast in startdata om tabellen `Movies` är tom. Vilket kan skapa ett X antal problem men för denna uppgift räcker detta gott och väl.

### Starta API:t

Kör från lösningens rotmapp:

```bash
dotnet run --project backend/Movie.Api/MovieApi.csproj
```

API:t använder följande adresser enligt utvecklingskonfigurationen:

- HTTPS: `https://localhost:7039`
- HTTP: `http://localhost:5266`

I utvecklingsläge finns Swagger UI tillgängligt på:

```text
https://localhost:7039/swagger
```

Swagger innehåller separata dokument för API version 1 och version 2.

### Starta Blazor-frontend

Öppna en separat terminal och kör:

```bash
dotnet run --project frontend/BlazorWebAppMovies/BlazorWebAppMovies.csproj
```

Frontendens API-basadress konfigureras i dess `appsettings.json` under `ApiBaseUrl`.

Kontrollera att adressen och protokollet (HTTP eller HTTPS) överensstämmer med den adress som API:t lyssnar på.

### Bygga hela lösningen

Från lösningens rotmapp:

```bash
dotnet build
```

## 6. API-versionering

API:t använder URL-segmentbaserad versionering.

Versionen anges direkt i URL:en:

```text
/api/v1/...
/api/v2/...
```

Två versioner finns tillgängliga:

- **v1:** API:ets grundläggande funktionalitet.
- **v2:** Innehåller samma grundläggande API-funktionalitet samt stöd för partiell uppdatering av filmer.

Swagger UI har separata dokument för respektive version.

## 7. API-endpoints

Samtliga endpoints nedan anges med versionsprefix. Om inget annat anges finns den grundläggande funktionaliteten i både v1 och v2.

### Filmer

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/v1/movies` | Hämtar filmer. Kan filtreras med `genre`, `year` och `actor`. |
| GET | `/api/v1/movies/{id}` | Hämtar en film. |
| POST | `/api/v1/movies` | Skapar en film. |
| PUT | `/api/v1/movies/{id}` | Uppdaterar en film. |
| DELETE | `/api/v1/movies/{id}` | Tar bort en film. |
| GET | `/api/v1/movies-view` | Hämtar kompletta filmer med detaljer, genrer, skådespelare och recensioner. |
| GET | `/api/v1/movies-view/{id}` | Hämtar en komplett film. |

Motsvarande grundläggande endpoints finns under `/api/v2`.

`/movies-view` returnerar enbart filmer som har både filmdetaljer och minst en skådespelare.

#### PATCH – endast v2

| Metod | Endpoint | Beskrivning |
|---|---|---|
| PATCH | `/api/v2/movies/{id}` | Utför en partiell uppdatering av en film och dess MovieDetails. |

PATCH använder JSON Patch och Content-Type:

```text
application/json-patch+json
```

Exempel på request body:

```json
[
  {
    "op": "replace",
    "path": "/title",
    "value": "The Matrix Reloaded"
  },
  {
    "op": "replace",
    "path": "/details/budget",
    "value": 150000000
  }
]
```

Flera egenskaper kan uppdateras i samma anrop. Det går även att uppdatera filmens grundinformation och MovieDetails samtidigt.

### Filmdetaljer

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/v1/moviedetails` | Hämtar alla filmdetaljer. |
| GET | `/api/v1/moviedetails/{id}` | Hämtar filmdetaljer med angivet ID. |
| GET | `/api/v1/movies/{id}/moviedetails` | Hämtar detaljerna för en specifik film. |
| POST | `/api/v1/movies/{movieId}/moviedetails` | Skapar detaljer för en film. |
| PUT | `/api/v1/moviedetails/{id}` | Uppdaterar filmdetaljer. |
| DELETE | `/api/v1/moviedetails/{id}` | Tar bort filmdetaljer. |

Motsvarande grundläggande endpoints finns under `/api/v2`.

### Skådespelare

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/v1/actors` | Hämtar alla skådespelare. |
| GET | `/api/v1/actors/{id}` | Hämtar en skådespelare. |
| POST | `/api/v1/actors` | Skapar en skådespelare. |
| PUT | `/api/v1/actors/{id}` | Uppdaterar en skådespelare. |
| DELETE | `/api/v1/actors/{id}` | Tar bort en skådespelare. |
| GET | `/api/v1/movies/{id}/actors` | Hämtar en films skådespelare med roller. |
| POST | `/api/v1/movies/{movieId}/actors/{actorId}` | Kopplar en skådespelare till en film och anger roll. |
| GET | `/api/v1/movie-actors/{id}` | Hämtar en koppling mellan film och skådespelare. |

Motsvarande grundläggande endpoints finns under `/api/v2`.

### Genrer

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/v1/genre` | Hämtar alla genrer. |
| GET | `/api/v1/genre/{id}` | Hämtar en genre. |
| POST | `/api/v1/genre` | Skapar en genre. Namnet måste vara unikt. |
| PUT | `/api/v1/genre/{id}` | Uppdaterar en genre. |
| DELETE | `/api/v1/genre/{id}` | Tar bort en genre. |
| GET | `/api/v1/movies/{id}/genre` | Hämtar en films genrer. |
| POST | `/api/v1/movie/{movieId}/genre/{genreId}` | Kopplar en genre till en film. |

Motsvarande grundläggande endpoints finns under `/api/v2`.

### Recensioner

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/v1/reviews` | Hämtar alla recensioner. |
| GET | `/api/v1/reviews/{id}` | Hämtar en recension. |
| GET | `/api/v1/movies/{id}/reviews` | Hämtar en films recensioner. |
| POST | `/api/v1/movies/{id}/reviews` | Skapar en recension för en film. Betyget ska vara mellan 1 och 5. |
| PUT | `/api/v1/reviews/{id}` | Uppdaterar en recension. |
| DELETE | `/api/v1/reviews/{id}` | Tar bort en recension. |

Motsvarande grundläggande endpoints finns under `/api/v2`.

## 8. Affärsregler och validering

API:t innehåller validering och affärsregler för att skydda databasens innehåll och säkerställa att inkommande data är giltig.

Exempel på regler:

- Filmtitlar måste vara unika.
- Genrenamn måste vara unika.
- Recensioners betyg måste vara mellan 1 och 5.
- Dokumentärer har särskilda regler för budget och antal skådespelare.
- En skådespelare får inte kopplas dubbelt till samma film.
- Ogiltiga sidnummer och negativa budgetvärden avvisas.
- En film som har en ålder på 20+ år visar enbart 5 recensioner istället för 10.

Fel hanteras genom egna exceptions och en gemensam exception middleware som returnerar lämpliga HTTP-statuskoder och ProblemDetails.

Exempel:

| HTTP-status | Betydelse |
|---|---|
| 400 Bad Request | Ogiltig indata eller bruten valideringsregel. |
| 404 Not Found | Den efterfrågade resursen finns inte. |
| 409 Conflict | Begäran står i konflikt med befintliga data, exempelvis en filmtitel som redan finns. |
| 500 Internal Server Error | Ett oväntat serverfel har inträffat. |

## 9. Tester

Projektet innehåller ett separat testprojekt:

```text
backend/tests/Movie.Services.Tests
```

Bygg hela lösningen med:

```bash
dotnet build
```

Kör testerna med:

```bash
dotnet test
```

---

## 10. Övrig information

- API-projektet (`Movie.Api`) är lösningens startup-projekt.
- Databasåtkomst och migrations hanteras i `Movie.Data`.
- Controllers ligger i `Movie.Presentation`.
- Affärslogiken ligger i `Movie.Services`.
- API:t dokumenteras med Swagger och stöder två API-versioner.
- Blazor-frontend och backend körs som separata applikationer.
- Blazor utgår från version 1 (/api/v1/) för sina HTTP-anrop.
- Enbart filmer som har actors och moviedetails kopplade på sig visas som MovieViewModel.
