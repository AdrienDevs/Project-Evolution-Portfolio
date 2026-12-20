# Tournament Manager

A semester project that shows how **one project idea evolves** while new backend and database concepts are learned: from a simple console program to a layered application with a relational database, and finally a Web API.

## Project idea

Tournament Manager lets a user organize sports tournaments:

- create tournaments (name, sport);
- add teams to a tournament;
- record match results (home team, away team, scores);
- see the **standings**: a win gives 3 points, a draw 1 point, a loss 0. Teams are sorted by points, then goal difference, then name.

The same idea is kept in all five milestones. Only the way it is built changes.

## Repository structure

```
TournamentManager/
  Milestone01_BasicConsole/
  Milestone02_OOP/
  Milestone03_LayeredConsole/
  Milestone04_Database/
  Milestone05_WebAPI/
  README.md
```

Each milestone is a complete project in the same Visual Studio solution. A milestone was created by copying the previous one and evolving the copy, so the differences between versions are visible.

## Evolution at a glance

| | M1 | M2 | M3 | M4 | M5 |
|---|---|---|---|---|---|
| **Interface** | Console | Console | Console | Console | HTTP API + Swagger |
| **Data model** | Strings and arrays | Classes | Classes + `User` | Classes + SQL tables | Classes + DTOs |
| **Structure** | One file | Models + menu | UI / Service / Repository | UI / Service / Repository | Controllers / Service / Repository |
| **Storage** | JSON | JSON | JSON | SQLite (Dapper) | SQLite (Dapper) |
| **Users** | No | No | Register / login / logout | Same | Basic authentication per request |
| **Validation** | In the menu | In the classes | In the services | In the services + SQL constraints | DTO annotations + services |

## Requirements

- Visual Studio with the ".NET desktop development" and "ASP.NET and web development" workloads
- .NET 8 SDK
- NuGet packages (restored automatically): `Dapper`, `Microsoft.Data.Sqlite` (M4, M5), `Swashbuckle.AspNetCore` 6.9.0 (M5)
- Optional: DB Browser for SQLite, to inspect `tournaments.db` and run `queries.sql`

---

## Milestone 01 - Basic Console Application

**What it demonstrates:** console menu, variables and basic types, conditions, loops, methods, collections, Add / List / Find / Delete, JSON file persistence.

**How it works:** teams are stored as strings in a `List<string>` and matches as `string[]` in a `List<string[]>`. The standings are computed in `ShowStandings()`. Everything lives in `Program.cs`. Data is saved to `teams.json` and `matches.json`.

**Limits (why M2 exists):** data is untyped (a score is a string that must be parsed), validation is scattered in the menu methods, and everything is in one file.

**How to run:** open the solution in Visual Studio, set `Milestone01_BasicConsole` as startup project, press F5.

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
- **service layer**: `AuthService` and `TournamentService` hold the business rules and validation (unique username, password length, unique tournament name per user);
- **repository layer**: `IUserRepository` and `ITournamentRepository` with JSON implementations, used through interfaces;
- dependency injection by constructor;
- **users**: `User` model, register / login / logout, a `Session` object that holds the current user;
- **password security**: passwords are never stored. A salted PBKDF2 hash is stored instead;
- **owner-specific data**: each tournament has an `OwnerId`, and every service method checks it, so a user cannot read another user's tournament.

**Why:** in M2 the menu mixed input, rules and file access. Separating them makes each part replaceable, for example JSON can be replaced by a database without touching the services or the UI. This is exactly what happens in M4.

**How to run:** set `Milestone03_LayeredConsole` as startup project, press F5. Register a user, log in, then create a tournament. Data is saved to `users.json` and `tournaments.json`.

---

## Milestone 04 - Database Application

**What changed from M3:** the JSON repositories were replaced by `SqlUserRepository` and `SqlTournamentRepository` (SQLite + Dapper). `Models/`, `Services/` and `UI/` are identical to M3. Only `Program.cs` changed: it initializes the database and creates the SQL repositories.

**Database design:**

```
Users 1 --< Tournaments 1 --< Teams
                  |
                  +--------< Matches >-- Teams (home team)
                                     \-- Teams (away team)
```

| Table | Key columns |
|---|---|
| `Users` | `Id` (PK), `Username` (UNIQUE), `PasswordHash`, `Salt` |
| `Tournaments` | `Id` (PK), `OwnerId` (FK to Users), `Name`, `Sport`, UNIQUE (`OwnerId`, `Name`) |
| `Teams` | PK (`TournamentId`, `Id`), FK `TournamentId` to Tournaments, UNIQUE (`TournamentId`, `Name`) |
| `Matches` | PK (`TournamentId`, `Id`), two FKs to Teams (home and away), scores, date |

**Database concepts added:**
- relational tables and the **relationships** User to Tournaments to Teams / Matches (one-to-many);
- **primary keys**, including composite keys `(TournamentId, Id)`, because team and match numbers are per tournament;
- **foreign keys** with `ON DELETE CASCADE`, and **two foreign keys** from `Matches` to the same table `Teams` (home and away);
- **constraints**: `UNIQUE` (username, team name per tournament), `CHECK` (scores >= 0, home team different from away team);
- **SQL queries** (see `queries.sql`): `JOIN`, `LEFT JOIN`, `GROUP BY`, `SUM` / `COUNT` with `CASE`, for example the standings computed directly in SQL;
- **transactions**: saving a tournament with its teams and matches is all-or-nothing.

**Backend concepts added:** Dapper mapping between rows and domain objects, parameterized queries (protection against SQL injection).

**Why:** JSON rewrites a whole file and has no relations or constraints. A database enforces integrity itself and can answer questions with queries.

**How to run:** set `Milestone04_Database` as startup project, press F5. The file `tournaments.db` is created automatically from `schema.sql` (the file is copied to the output folder at build). Open `tournaments.db` with DB Browser for SQLite to run the queries in `queries.sql`.

---

## Milestone 05 - Basic Web API

**What changed from M4:** the console interface was replaced by an ASP.NET Core Web API. `Models/` and the SQL repositories are unchanged. `TournamentService` gained `UpdateTournament`, and the services now throw `NotFoundException` and `ConflictException` (both inherit from `ArgumentException`) so that the API can return precise status codes.

**Endpoints:**

| Method | Route | Success | Errors |
|---|---|---|---|
| POST | `/api/auth/register` | 201 | 400, 409 |
| GET | `/api/tournaments` | 200 | 401 |
| GET | `/api/tournaments/{id}` | 200 | 401, 404 |
| POST | `/api/tournaments` | 201 | 400, 401, 409 |
| PUT | `/api/tournaments/{id}` | 204 | 400, 401, 404, 409 |
| DELETE | `/api/tournaments/{id}` | 204 | 401, 404 |
| POST | `/api/tournaments/{id}/teams` | 201 | 400, 401, 404, 409 |
| DELETE | `/api/tournaments/{id}/teams/{name}` | 204 | 401, 404 |
| POST | `/api/tournaments/{id}/matches` | 201 | 400, 401, 404 |
| GET | `/api/tournaments/{id}/standings` | 200 | 401, 404 |

**Backend concepts added:**
- **REST endpoints** with GET, POST, PUT and DELETE on the main entity (`Tournament`) and its sub-resources (teams, matches, standings);
- **DTOs** (`CreateTournamentDto`, `TournamentDetailsDto`, `StandingDto`, ...) and a `Mapper`: the API never exposes domain objects directly;
- **validation** with data annotations (`[Required]`, `[StringLength]`, `[Range]`); invalid input returns 400;
- **correct HTTP status codes**: 200, 201 (with a `Location` header), 204, 400, 401, 404, 409;
- an **exception filter** that converts service exceptions into `ProblemDetails` responses, so controllers stay thin;
- the **dependency injection container** with scoped services (one `Session` per HTTP request);
- **HTTP Basic authentication** through an authorization filter: each request carries the username and password, and a user only sees their own tournaments (another user's id returns 404);
- **Swagger / OpenAPI** with an Authorize button, available at `/swagger`.

**Database concepts used:** the same SQLite schema as M4.

**Why:** a console program serves one user at a time. An API lets any client (browser, mobile app, Postman) use the same business rules over HTTP.

**How to run:**
1. Set `Milestone05_WebAPI` as startup project and press F5. Accept the development certificate if Windows asks.
2. Swagger opens at `https://localhost:<port>/swagger`.
3. Call `POST /api/auth/register` to create a user.
4. Click **Authorize** and enter the username and password.
5. Try the tournament endpoints (create a tournament, add teams, record matches, get the standings).

**Limit:** Basic authentication sends the password with every request, so it must only be used over HTTPS. A production API would use tokens (for example JWT).

---

## Summary of what each step added

| Step | Backend concepts | Database concepts |
|---|---|---|
| M1 | menu, loops, methods, collections, JSON | none (files) |
| M2 | classes, encapsulation, constructors | none (files) |
| M3 | layers, interfaces, dependency injection, authentication, ownership | none (files) |
| M4 | Dapper, parameterized queries, repository swap | tables, keys, foreign keys, constraints, joins, aggregates, transactions |
| M5 | REST, DTOs, validation, status codes, Swagger, filters | same schema, accessed through the API |
