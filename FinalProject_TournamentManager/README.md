# Tournament Manager

A semester project that shows how **one project idea evolves** while new backend and database concepts are learned: from a simple console program, to a layered application with a database, to a Web API, and finally to a complete backend with Entity Framework Core, SQL Server, JWT authentication and authorization.

## Project idea

Tournament Manager lets a user organize sports tournaments:

- create tournaments (name, sport);
- add teams to a tournament;
- record match results (home team, away team, scores);
- see the **standings**: a win gives 3 points, a draw 1 point, a loss 0. Teams are sorted by points, then goal difference, then name.

The same idea is kept in all versions. Only the way it is built changes.

## Repository structure

```
TournamentManager/
  Milestone01_BasicConsole/
  Milestone02_OOP/
  Milestone03_LayeredConsole/
  Milestone04_Database/
  Milestone05_WebAPI/
  FinalProject_TournamentManager/     <- final version (Assignment 2)
  README.md
```

Each version is a complete project in the same Visual Studio solution. A version was created by copying the previous one and evolving the copy, so the differences between versions are visible.

## Evolution at a glance

| | M1 | M2 | M3 | M4 | M5 | **Final** |
|---|---|---|---|---|---|---|
| **Interface** | Console | Console | Console | Console | Web API + Swagger | Web API + Swagger |
| **Data model** | Strings, arrays | Classes | Classes + `User` | Classes + SQL tables | Classes + DTOs | EF Core entities + DTOs |
| **Structure** | One file | Models + menu | UI / Service / Repository | UI / Service / Repository | Controllers / Service / Repository | Controllers / Service / Repository |
| **Storage** | JSON | JSON | JSON | SQLite + Dapper | SQLite + Dapper | **SQL Server + EF Core + migration** |
| **Users** | No | No | Register / login | Same | Basic auth per request | **Register / login / JWT** |
| **Authorization** | No | No | Owner filter | Owner filter | Owner check (404) | **Owner check (403)** |
| **Sample data** | No | No | No | No | No | **Seeder (2 users)** |

## Requirements

- Visual Studio with the ".NET desktop development" and "ASP.NET and web development" workloads
- .NET SDK matching the project target framework
- SQL Server Express **LocalDB** (installed with Visual Studio) for the final project
- NuGet packages (restored automatically):
  - M4: `Dapper`, `Microsoft.Data.Sqlite`
  - M5: `Dapper`, `Microsoft.Data.Sqlite`, `Swashbuckle.AspNetCore` 6.9.0
  - Final: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore` 6.9.0

---

## Milestone 01 - Basic Console Application

**What it demonstrates:** console menu, variables and basic types, conditions, loops, methods, collections, Add / List / Find / Delete, JSON file persistence.

**How it works:** teams are stored as strings in a `List<string>` and matches as `string[]` in a `List<string[]>`. The standings are computed in `ShowStandings()`. Everything lives in `Program.cs`. Data is saved to `teams.json` and `matches.json`.

**Limits (why M2 exists):** data is untyped (a score is a string that must be parsed), validation is scattered in the menu methods, and everything is in one file.

**How to run:** set `Milestone01_BasicConsole` as startup project, press F5.

---

## Milestone 02 - OOP and Persistence

**What changed from M1:** strings and `string[]` became the classes `Team`, `Match` and `Tournament`. The standings logic moved from `Program.cs` into `Tournament.GetStandings()`, and now also shows wins, draws, losses and goal difference.

**Backend concepts added:**
- classes, objects, properties and constructors;
- encapsulation: get-only properties, private lists exposed as `IReadOnlyList`, validation inside constructors and methods (a `Match` cannot have a negative score or a team playing itself);
- JSON persistence of the whole `Tournament` object with `System.Text.Json` and `[JsonConstructor]`.

**Why:** an invalid object can no longer exist, and the rules live in the domain model instead of the menu.

**Limits (why M3 exists):** the menu still handles both the user interface and the file saving, and there are no users.

**How to run:** set `Milestone02_OOP` as startup project, press F5. Data is saved to `tournament.json`.

---

## Milestone 03 - Layered Multi-user Console Application

**What changed from M2:** the code is split into three layers and users were added.

```
ConsoleUI  ->  AuthService / TournamentService  ->  IUserRepository / ITournamentRepository  ->  JSON files
(presentation)        (service layer)                      (repository layer)
```

**Backend concepts added:**
- **presentation layer**: `ConsoleUI` only reads input and prints output;
- **service layer**: `AuthService` and `TournamentService` hold the business rules and validation;
- **repository layer**: interfaces with JSON implementations;
- dependency injection by constructor;
- **users**: register / login / logout, a `Session` object that holds the current user;
- **password security**: a salted PBKDF2 hash is stored, never the password;
- **owner-specific data**: each tournament has an `OwnerId`, checked in every service method.

**Why:** in M2 the menu mixed input, rules and file access. Separating them makes each part replaceable, which is exactly what happens in M4.

**How to run:** set `Milestone03_LayeredConsole` as startup project, press F5. Register a user, log in, then create a tournament. Data is saved to `users.json` and `tournaments.json`.

---

## Milestone 04 - Database Application

**What changed from M3:** the JSON repositories were replaced by SQL repositories (SQLite + Dapper). `Models/`, `Services/` and `UI/` are identical to M3. Only `Program.cs` changed.

**Database concepts added:**
- relational tables `Users`, `Tournaments`, `Teams`, `Matches` and one-to-many relationships;
- primary keys, including composite keys `(TournamentId, Id)`;
- foreign keys with `ON DELETE CASCADE`, and two foreign keys from `Matches` to `Teams` (home and away);
- constraints: `UNIQUE`, `CHECK` (scores >= 0, home team different from away team);
- SQL queries with `JOIN`, `GROUP BY`, `SUM`/`COUNT` with `CASE` (`queries.sql`);
- transactions when saving a tournament with its teams and matches.

**Backend concepts added:** Dapper mapping, parameterized queries (protection against SQL injection).

**How to run:** set `Milestone04_Database` as startup project, press F5. The file `tournaments.db` is created automatically from `schema.sql`.

---

## Milestone 05 - Basic Web API

**What changed from M4:** the console interface was replaced by an ASP.NET Core Web API. `Models/` and the SQL repositories are unchanged. The services now throw `NotFoundException` and `ConflictException` so the API can return precise status codes.

**Backend concepts added:** REST endpoints (GET, POST, PUT, DELETE), DTOs and a mapper, validation with data annotations, correct HTTP status codes, an exception filter, the dependency injection container, HTTP Basic authentication, and Swagger / OpenAPI.

**How to run:** set `Milestone05_WebAPI` as startup project, press F5, and use Swagger at `/swagger`. Register a user, click Authorize, then try the endpoints.

**Limit (why the final project exists):** Basic authentication sends the password with every request, there is no real login, data access is hand-written SQL with Dapper, and there is no sample data.

---

## Final Project - FinalProject_TournamentManager (Assignment 2)

### What changed from Milestone 5

| Area | Milestone 5 | Final project |
|---|---|---|
| Data access | Dapper + hand-written SQL | **Entity Framework Core** (`AppDbContext`, entities, **migration**) |
| Database | SQLite | **SQL Server** (LocalDB) |
| Authentication | Basic auth on every request | `POST /api/auth/login` returns a **JWT**; protected endpoints use `[Authorize]` |
| Current user | `Session` object | `ICurrentUserService` reads the user from the token claims |
| Ownership violation | 404 | **403 Forbidden** (404 only if the tournament does not exist) |
| Sample data | none | `DbSeeder` creates two users with tournaments, teams and matches |
| Domain logic | in model classes | in `TournamentService` (entities are plain EF Core classes) |

**Unchanged from M5:** the controllers (only `[Authorize]` replaced the Basic auth filter), the DTOs, the mapper, Swagger and the layered structure. This shows that the layering made it possible to replace the data layer and the authentication without rewriting the API.

### Architecture

```
Client or Swagger
   -> ASP.NET Core API (Controllers, JWT authentication, exception filter)
      -> Service layer (AuthService, TournamentService: business rules and validation)
         -> Repository layer (IUserRepository, ITournamentRepository, EF Core implementations)
            -> Entity Framework Core (AppDbContext, migrations)
               -> SQL Server database
```

| Layer | Folder | Responsibility |
|---|---|---|
| Controllers | `Controllers/` | HTTP only: receive DTOs, call a service, return status codes. No SQL, no business rules. |
| DTOs and mapping | `Dtos/` | Input DTOs with validation, output DTOs, `Mapper`. Entities are never returned directly. |
| Services | `Services/` | Business logic, validation, ownership checks, password hashing, JWT creation. |
| Repositories | `Repositories/` | Database access through EF Core. |
| Data | `Data/`, `Entities/`, `Migrations/` | `AppDbContext`, entities, migrations, seeder. |
| Infrastructure | `Infrastructure/` | Exception filter (exception to status code), current user service. |

Dependency injection is configured in `Program.cs`: the services depend on interfaces (`IUserRepository`, `ITournamentRepository`, `ICurrentUserService`), and the container provides the implementations.

### Database design

```
Users 1 --< Tournaments 1 --< Teams
                  |
                  +--------< Matches >-- Teams (home team)
                                     \-- Teams (away team)
```

| Table | Key columns and constraints |
|---|---|
| `Users` | `Id` (PK), `Username` (unique, max 20), `PasswordHash`, `Salt` |
| `Tournaments` | `Id` (PK), `OwnerId` (FK to Users, cascade delete), `Name`, `Sport`, unique (`OwnerId`, `Name`) |
| `Teams` | `Id` (PK), `TournamentId` (FK to Tournaments, cascade delete), `Name`, unique (`TournamentId`, `Name`) |
| `Matches` | `Id` (PK), `TournamentId` (FK), `HomeTeamId` and `AwayTeamId` (FKs to Teams, restrict), scores, `PlayedOn`, check constraint (scores >= 0 and home team different from away team) |

Notes:
- `Matches` has two foreign keys to `Teams`. They use `Restrict` instead of cascade, because SQL Server rejects several cascade paths to the same table. The service removes a team's matches before removing the team.
- Compared with Milestone 4, keys are now generated identity keys instead of composite keys, which is the natural choice with EF Core.
- The schema is created by the EF Core migration `InitialCreate` (folder `Migrations/`). The migration is applied automatically at startup (`Database.Migrate()`), and can also be applied with `Update-Database`.

### Authentication, password security and authorization

- **Registration:** `POST /api/auth/register` validates the input and stores a **salted PBKDF2 hash** (SHA-256, 100,000 iterations, 16-byte random salt). Passwords are never stored or logged.
- **Login:** `POST /api/auth/login` verifies the hash (constant-time comparison) and returns a **JWT** (HMAC-SHA256, 60 minutes) containing the user id (`sub`) and username.
- **Protected endpoints:** all `/api/tournaments/...` endpoints and `GET /api/auth/me` use `[Authorize]`. Without a valid token the API returns **401**.
- **Current authenticated user:** `ICurrentUserService` reads the claims of the token. Services never touch HTTP directly.
- **Ownership rules:** every tournament belongs to one user (`OwnerId`). `TournamentService.GetOwnedOrThrow` returns **404** if the tournament does not exist and **403** if it belongs to another user. All sub-resources (teams, matches, standings) go through this check.
- The JWT signing key is in `appsettings.json` for development only. A real deployment would store it in user secrets or an environment variable.

### API endpoints

| Method | Route | Auth | Success | Errors |
|---|---|---|---|---|
| POST | `/api/auth/register` | no | 201 | 400, 409 |
| POST | `/api/auth/login` | no | 200 | 400, 401 |
| GET | `/api/auth/me` | yes | 200 | 401 |
| GET | `/api/tournaments` | yes | 200 | 401 |
| GET | `/api/tournaments/{id}` | yes | 200 | 401, 403, 404 |
| POST | `/api/tournaments` | yes | 201 | 400, 401, 409 |
| PUT | `/api/tournaments/{id}` | yes | 204 | 400, 401, 403, 404, 409 |
| DELETE | `/api/tournaments/{id}` | yes | 204 | 401, 403, 404 |
| POST | `/api/tournaments/{id}/teams` | yes | 201 | 400, 401, 403, 404, 409 |
| DELETE | `/api/tournaments/{id}/teams/{name}` | yes | 204 | 401, 403, 404 |
| POST | `/api/tournaments/{id}/matches` | yes | 201 | 400, 401, 403, 404 |
| GET | `/api/tournaments/{id}/standings` | yes | 200 | 401, 403, 404 |

Status codes used: 200, 201, 204, 400, 401, 403, 404, 409. A single exception filter (`ApiExceptionFilter`) converts service exceptions into `ProblemDetails` responses, so controllers contain no error-handling code.

### Validation

- Input DTOs use data annotations (`[Required]`, `[StringLength]`, `[Range]`). Invalid bodies return **400** automatically.
- Services validate the business rules: unique username, password length, unique tournament name per user, unique team name per tournament, existing teams, a team cannot play itself, scores >= 0.
- The database enforces the same rules (unique indexes, check constraint, foreign keys).

### Sample data

At startup the `DbSeeder` creates, if the database is empty:

| User | Password | Data |
|---|---|---|
| `demo` | `Demo123!` | Tournament "Vilnius Spring Cup" (football): 6 teams, 8 matches |
| `alice` | `Alice123!` | Tournament "Alice Basketball League" (basketball): 3 teams, 2 matches |

Logging in as `demo` and opening alice's tournament returns **403**, which demonstrates the ownership rule.

### SQL queries

The file `queries.sql` contains four queries on the SQL Server database:
1. standings of a tournament (`LEFT JOIN`, `GROUP BY`, `SUM` with `CASE`);
2. matches with team names (two joins on the same table);
3. filtering: matches with three goals or more;
4. aggregation per user: tournaments, teams, matches and average goals per match.

### How to run

1. Open the solution in Visual Studio and set `FinalProject_TournamentManager` as startup project.
2. Check that SQL Server LocalDB exists (`sqllocaldb info` shows `MSSQLLocalDB`). The connection string is in `appsettings.json`.
3. Press **Ctrl+F5**. The database `TournamentManagerDb` is created and seeded at startup. Swagger opens at `/swagger`.
4. Call `POST /api/auth/login` with `{"username":"demo","password":"Demo123!"}`.
5. Click **Authorize** in Swagger and paste the token.
6. Try the endpoints, for example `GET /api/tournaments` and `GET /api/tournaments/1/standings`.
7. Open **View → SQL Server Object Explorer** to inspect the tables, and run `queries.sql`.

To recreate the migration from scratch (Package Manager Console, default project = the final project):
```
Add-Migration InitialCreate
Update-Database
```

### Test checklist

| Test | Expected |
|---|---|
| `GET /api/tournaments` without a token | 401 |
| Login with a wrong password | 401 |
| Login as `demo` | 200 + token |
| `GET /api/tournaments` with the token | 200 |
| `POST /api/tournaments` with an empty name | 400 |
| Create a tournament with an existing name | 409 |
| `GET /api/tournaments/999` | 404 |
| `GET /api/tournaments/2` as `demo` (alice's tournament) | 403 |
| `PUT` then `DELETE` on your own tournament | 204 |

---

 What each step added

| Step | Backend concepts | Database concepts |
|---|---|---|
| M1 | menu, loops, methods, collections, JSON | none (files) |
| M2 | classes, encapsulation, constructors | none (files) |
| M3 | layers, interfaces, dependency injection, authentication, ownership | none (files) |
| M4 | Dapper, parameterized queries, repository swap | tables, keys, foreign keys, constraints, joins, aggregates, transactions |
| M5 | REST, DTOs, validation, status codes, Swagger, filters | same schema, accessed through the API |
| Final | EF Core, migrations, JWT, current user, 403 ownership, seeding | SQL Server, EF Core mapping, identity keys, cascade rules, check constraints |

