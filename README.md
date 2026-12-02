# Movie API

## 1. Projektbeskrivning

Movie API är ett ASP.NET Core Web API-projekt som använder Entity Framework Core (EF Core) för att hantera en filmdatabas i SQL Server.

Projektet använder Code First, vilket innebär att databasens struktur definieras genom C#-modeller. EF Core Migrations används sedan för att skapa och uppdatera databasen utifrån modellerna.

Databasen heter MovieDb.

**Tekniker**

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* EF Core Migrations
* C#

## 2. Databasens struktur

Databasen består av följande tabeller:

| Tabell | Beskrivning |
| --- | --- |
| Movie | Grundinformation om filmer |
| MovieDetails | Fördjupad information om en film |
| Review | Recensioner av filmer |
| Actor | Skådespelare |
| Genre | Filmgenrer |
| MovieActor | Koppling mellan filmer och skådespelare |
| MovieGenre | Koppling mellan filmer och genrer |

## 3. Relationer och designbeslut

### Movie - MovieDetails (1:1)
En film kan ha noll eller en post med detaljer.

MovieDetails är valfri eftersom en film ska kunna skapas innan all fördjupad information finns tillgänglig.

* Movie.MovieDetails är nullable.
* MovieDetails.MovieId är en obligatorisk foreign key.
* En MovieDetails-post måste tillhöra en film.
* En film kan sakna MovieDetails.

Detta är ett medvetet designbeslut som gör det möjligt att komplettera informationen senare.

### Movie – Review (1:N)
En film kan ha flera recensioner, men varje recension tillhör en film.

* Movie.Reviews är en samling.
* Review.MovieId är foreign key.
* Review.Movie pekar på filmen som recensionen tillhör.

Betyget ska vara mellan 1 och 5.

### Movie – Actor (N:M)
En film kan ha flera skådespelare och en skådespelare kan medverka i flera filmer.

Relationen hanteras genom kopplingstabellen MovieActor.

Den innehåller:
* Id
* MovieId
* ActorId
* Role

Role anger vilken roll skådespelaren har i filmen.

Jag hade kunnat skapa en sammansatt primärnyckel med (MovieId, ActorId) vilket förutsätter att enbart en skådespelare per film.
Detta hindrar att registrera filmer där en skådespelare spelar flera olika karaktärer, såsom Austin Powers. Av denna anledning har jag valt att varje koppling har en egen PK.

### Movie – Genre (N:M)
En film kan tillhöra flera genrer och en genre kan användas av flera filmer.
Relationen hanteras genom kopplingstabellen MovieGenre.

Den innehåller:
* MovieId
* GenreId

Denna tabell använder en sammansatt primärnyckel: (MovieId, GenreId)

Genre ligger i en separat tabell för att undvika att samma genre behöver skrivas in och lagras på nytt för varje film.

### Flödesschema

![Movie API Logo](./movie.drawio.png)

## 4. Kom igång

### Förutsättningar

* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* SQL Server (till exempel SQL Server Express eller LocalDB)
* EF Core CLI-verktyget:

```bash
dotnet tool install --global dotnet-ef
```

Skapa en tom databas med namnet MovieDb i SQL SERVER MANAGEMENT STUDIO.

### Anslutningssträng

Anslutningssträngen `MovieDbConnection` finns i `appsettings.json` och pekar som standard på en specifik lokal SQL Server-instans (`LYNX\SQLEXPRESS`). Ändra den så att den matchar din egen miljö, till exempel för LocalDB:

```json
"ConnectionStrings": {
  "MovieDbConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MovieDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Skapa databasen

Kör från projektets rotmapp:

```bash
dotnet ef database update
```

Kommandot skapar databasen MovieDb och kör alla migrations. Testdata (filmer, skådespelare, genrer, filmdetaljer, recensioner och kopplingar) läggs in av `MovieDbSeeder`, som är registrerad med `UseSeeding` i `Program.cs`. Seedern lägger bara in data om tabellen Movies är tom.

### Starta API:t

```bash
dotnet run --launch-profile https
```

API:t startar på `https://localhost:7039` och `http://localhost:5266`. I utvecklingsläge öppnas Swagger UI på `/swagger`, där alla endpoints kan testas.

## 5. API-endpoints

### Filmer

| Metod | Endpoint | Beskrivning |
| --- | --- | --- |
| GET | `/api/movies` | Hämtar alla filmer. Kan filtreras med `?genre=`, `?year=` och `?actor=` |
| GET | `/api/movies/{id}` | Hämtar en film |
| POST | `/api/movies` | Skapar en film |
| PUT | `/api/movies/{id}` | Uppdaterar en film |
| DELETE | `/api/movies/{id}` | Tar bort en film |
| GET | `/api/movies-view` | Hämtar kompletta filmer med detaljer, genrer, skådespelare och recensioner |
| GET | `/api/movies-view/{id}` | Hämtar en komplett film |

`/api/movies-view` returnerar enbart filmer som har både filmdetaljer och minst en skådespelare.

### Filmdetaljer

| Metod | Endpoint | Beskrivning |
| --- | --- | --- |
| GET | `/api/moviedetails` | Hämtar alla filmdetaljer |
| GET | `/api/moviedetails/{id}` | Hämtar filmdetaljer |
| GET | `/api/movies/{id}/moviedetails` | Hämtar detaljerna för en specifik film |
| POST | `/api/movies/{movieId}/moviedetails` | Skapar detaljer för en film |
| PUT | `/api/moviedetails/{id}` | Uppdaterar filmdetaljer |
| DELETE | `/api/moviedetails/{id}` | Tar bort filmdetaljer |

### Skådespelare

| Metod | Endpoint | Beskrivning |
| --- | --- | --- |
| GET | `/api/actors` | Hämtar alla skådespelare |
| GET | `/api/actors/{id}` | Hämtar en skådespelare |
| POST | `/api/actors` | Skapar en skådespelare |
| PUT | `/api/actors/{id}` | Uppdaterar en skådespelare |
| DELETE | `/api/actors/{id}` | Tar bort en skådespelare |
| GET | `/api/movies/{id}/actors` | Hämtar en films skådespelare med roller |
| POST | `/api/movies/{movieId}/actors/{actorId}` | Kopplar en skådespelare till en film och anger roll |
| GET | `/api/movie-actors/{id}` | Hämtar en koppling mellan film och skådespelare |

### Genrer

| Metod | Endpoint | Beskrivning |
| --- | --- | --- |
| GET | `/api/genre` | Hämtar alla genrer |
| GET | `/api/genre/{id}` | Hämtar en genre |
| POST | `/api/genre` | Skapar en genre. Namnet måste vara unikt |
| PUT | `/api/genre/{id}` | Uppdaterar en genre |
| DELETE | `/api/genre/{id}` | Tar bort en genre |
| GET | `/api/movies/{id}/genre` | Hämtar en films genrer |
| POST | `/api/movie/{movieId}/genre/{genreId}` | Kopplar en genre till en film |

### Recensioner

| Metod | Endpoint | Beskrivning |
| --- | --- | --- |
| GET | `/api/reviews` | Hämtar alla recensioner |
| GET | `/api/reviews/{id}` | Hämtar en recension |
| GET | `/api/movies/{id}/reviews` | Hämtar en films recensioner |
| POST | `/api/movies/{id}/reviews` | Skapar en recension för en film. Betyget ska vara mellan 1 och 5 |
| PUT | `/api/reviews/{id}` | Uppdaterar en recension |
| DELETE | `/api/reviews/{id}` | Tar bort en recension |