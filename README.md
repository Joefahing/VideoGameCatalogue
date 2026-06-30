# Video Game Catalogue

A full-stack CRUD application for browsing and managing a video game catalogue. Built with .NET 10 (ASP.NET Core Web API) and Angular 22.

---

## Project Structure

```
Assignment/
├── server/   # ASP.NET Core Web API
└── client/   # Angular 22 SPA
```

---

## Configuration

### Server — SQL Connection String

Open `server/appsettings.Development.json` and update the `DefaultConnection` value to point to your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=VideoGameCatalogue;User Id=sa;Password=yourpassword;TrustServerCertificate=True;"
  }
}
```

The application uses **SQL Server** via Entity Framework Core. After updating the connection string, apply migrations to create the schema and seed data:

```bash
cd server
dotnet ef database update
```

### Client — API Base URL

Open `client/src/environments/environment.development.ts` and update `apiBaseUrl` to match your server's address:

```ts
export const environment = {
  apiBaseUrl: 'http://localhost:5115/api/videogames'
};
```

This value is injected into `VideoGameService` at build time. Change it here if your server runs on a different port or host.

---

## Running the Application

### Server

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd server
dotnet run
```

The API will be available at `http://localhost:5115`. The `http` launch profile is used by default (no browser launch).

### Client

Requires [Node.js](https://nodejs.org) and the Angular CLI.

```bash
cd client
npm install
npm run start
```

The app will be available at `http://localhost:4200`.

---

## Database Structure

Three tables managed by Entity Framework Core migrations:

### `VideoGames`

| Column             | Type              | Notes                          |
|--------------------|-------------------|--------------------------------|
| `Id`               | `int` (PK)        |                                |
| `Name`             | `nvarchar(250)`   | Non-empty, trimmed             |
| `Description`      | `nvarchar(max)`   |                                |
| `Picture`          | `nvarchar(max)`   | Nullable                       |
| `Price`            | `decimal(10, 4)`  | Must be ≥ 0                    |
| `PlatformId`       | `int` (FK)        | References `Platforms`         |
| `CreatedDate`      | `datetime2`       | Defaults to `GETUTCDATE()`     |
| `LastModifiedDate` | `datetime2`       | Defaults to `GETUTCDATE()`     |

### `Platforms`

| Column | Type            | Notes          |
|--------|-----------------|----------------|
| `Id`   | `int` (PK)      |                |
| `Name` | `nvarchar(250)` | Non-empty, trimmed |

Seeded with: PC, PlayStation 5, Xbox Series X, Nintendo Switch.

### `Genres`

| Column | Type           | Notes          |
|--------|----------------|----------------|
| `Id`   | `int` (PK)     |                |
| `Name` | `nvarchar(50)` | Non-empty, trimmed |

Seeded with: Action, RPG, Sports, Strategy.

### `VideoGameGenres` (join table)

Many-to-many between `VideoGames` and `Genres`. No extra columns.

---

## API Endpoints

All routes are prefixed with `/api/videogames`.

| Method   | Route            | Description                                              | Response         |
|----------|------------------|----------------------------------------------------------|------------------|
| `GET`    | `/`              | Returns all video games with their platform and genres   | `200 VideoGameDto[]` |
| `GET`    | `/{id}/edit`     | Returns a single game plus all available genres and platforms (used to populate edit form dropdowns) | `200 EditVideoGameDto` |
| `PUT`    | `/{id}`          | Updates an existing video game                           | `204 No Content` |
| `DELETE` | `/{id}`          | Deletes a video game by ID                               | `204 No Content` |

`404 Not Found` is returned by `GET /{id}/edit` and `PUT`/`DELETE` when the game does not exist.
