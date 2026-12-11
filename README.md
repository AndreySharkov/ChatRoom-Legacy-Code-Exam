# ChatRoom Legacy Code Exam

Completed solution for the Software Engineering exam on maintaining legacy code.
The source is based on the supplied SoftUni exam skeleton.

**Student:** Andrey Sharkov
**Class:** _fill in your class_

## What was done

### 1. Framework upgrade (.NET 6 → .NET 10 LTS)

- All five projects upgraded from `net6.0` to `net10.0`.
- Required SDK: **.NET 10 SDK** (developed and verified with 10.0.400).
- NuGet dependencies aligned to compatible stable versions:
  - Entity Framework Core, EF Core SqlServer, EF Core InMemory, EF Core Tools and
    ASP.NET Core Identity packages: **10.0.16** (previously mixed 6.0.11 / 7.0.0).
  - Test tooling updated: Microsoft.NET.Test.Sdk 17.14.2, NUnit 3.14.0,
    NUnit3TestAdapter 4.6.0, NUnit.Analyzers 3.10.0, coverlet.collector 6.0.4, Moq 4.20.72.
- Removed obsolete/conflicting dependencies:
  - `Microsoft.AspNetCore.Identity` 2.2.0 (legacy pre-Core-3.0 package) removed from
    `ChatRoom.Data`; the modern `Identity.EntityFrameworkCore` package provides everything needed.
  - `Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation` removed from `ChatRoom.WebApp`
    (it was never used in `Program.cs` and dragged in an old Razor compiler that broke builds).
  - `Microsoft.VisualStudio.Web.CodeGeneration.Design` removed (design-time scaffolding only;
    its transitive dependencies conflicted with the .NET 10 Razor source generator).
- Added a `[TearDown]` method to `UnitTestsBase` to dispose the test database context
  (required by the newer NUnit analyzers).

### 2. Refactoring — service layer extraction

- Business logic and database access extracted from the controllers into the supplied
  service classes (`ChatService`, `HomeService`, `MessageService`, `UserService`).
- Service methods defined in the interfaces under `ChatRoom.Services/Contracts`.
- Service view models organized under `ChatRoom.Services/Models` (`ChatRoom`, `Home`,
  `Message` namespaces); the web application's view models derive from them so the
  controllers can pass models straight to the services.
- All services registered through dependency injection in `Program.cs`
  (`AddScoped<IChatService, ChatService>` etc.).
- Controllers now depend only on the service interfaces — no direct
  `ApplicationDbContext` queries remain in controllers. Request handling, model
  validation and HTTP responses (including authorization checks) stay in the controllers.

### 3. Asynchronous database operations

- All database operations in the services are asynchronous (`FindAsync`,
  `FirstOrDefaultAsync`, `AnyAsync`, `ToListAsync`, `SaveChangesAsync`) and are
  awaited through the service contracts and controller actions.
- No `Task.Run`, `.Result` or `.Wait()` blocking is used.

### 4. Room membership management (Add/Remove User)

- `AddUser` GET shows users who are not already members of the selected room;
  the POST action adds the selected user without creating duplicate memberships.
- `RemoveUser` GET shows the current members; the POST action removes the selected
  membership. A new `RemoveUser.cshtml` view reuses the existing `_UserFormPartial` markup.
- Only the room owner can manage members: ownership is enforced in the service layer
  and the controllers return 401/404 for invalid requests without corrupting data.
- After a successful addition or removal the user is redirected to the room details
  page, which shows the up-to-date membership list.

### 5. Automated tests

- Every provided test method implemented with meaningful assertions, plus additional
  tests for edge cases. 22 tests total, all passing, using the EF Core InMemory
  database from `ChatRoom.Tests.Common` (no SQL Server required).
- Coverage: room details (member and non-member), room creation, deletion
  (owner and non-owner), editing (owner and non-owner), a user's rooms, message
  creation, candidate lists for add/remove, successful add/remove, duplicate-add
  attempts, invalid room/user cases, and non-owner membership management attempts.

## Local database setup

The web application uses SQL Server. The default connection string in
`appsettings.json` targets SQL Server Express LocalDB (Windows).

For other environments (e.g. Linux with SQL Server in Docker), create
`ChatRoom.WebApp/appsettings.Local.json` (gitignored — do not commit credentials):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1433;Database=ChatRoom;User Id=sa;Password=...;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

`Program.cs` loads `appsettings.Local.json` optionally, so it overrides the default
connection string when present. The database is created and seeded automatically on
first run (`EnsureCreated` + seed data).

## Running the application and tests

From the solution directory:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

Use the development URL printed by the application. The supplied launch profile uses
`https://localhost:13369` and `http://localhost:13370`.

Demonstration accounts (username = password): `guest`, `guest2`, `maria`.

> Note: on some .NET 10 SDK builds the Razor source generator can intermittently fail
> with a false `RZ1021` error (a known JIT bug, dotnet/roslyn#85656). If that happens,
> run `dotnet build-server shutdown` and rebuild.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project is at
<https://github.com/SoftUni/ChatRoom>. Existing third-party license files are
retained in `ChatRoom.WebApp/wwwroot/lib`.