# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

ASP.NET Core Web API (.NET 10) for a small shop, using EF Core with SQL Server, plus static HTML/JS pages served from `wwwroot`. Commands and paths below are relative to this directory.

## Commands

```
dotnet build MyWebApi.slnx
dotnet run --project MyWebApi --launch-profile http     # http://localhost:5069/home.html
dotnet run --project MyWebApi --launch-profile https    # https://localhost:7087
dotnet format MyWebApi.slnx                             # applies .editorconfig
```

Run the tests with `dotnet test MyWebApi.slnx`. `Tests/Services` mocks the repositories; `Tests/Repositories` needs LocalDB and uses its own database, `API_project359_Tests`, which is created from `Database/create.sql` and deleted on every run.

The connection string is `ConnectionStrings:ShopDb` in `MyWebApi/appsettings.json` (LocalDB by default). There are no EF migrations. Set up a new database with:

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE API_project359"
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d API_project359 -i Database/create.sql
```

`Database/upgrade.sql` converts a database with the original schema (text dates and numbers, IDs without defaults) and keeps its data.

## Architecture

Requests flow controller → service → repository → `ShopContext`, with an interface for each service and repository, registered in `Program.cs`.

- Repositories work with entities (`Repository/Models`, namespace `Repositories.Models`). Services convert them to records from `DTOs/` using the `ToDTO()` extensions in `Services/Mapping.cs`. Controllers only see DTOs; never return entities, since they have circular navigation properties and `User` holds the password hash.
- Folder names differ from project names and namespaces: `Repository/` is `Repositories`, and `Entity/` is `Entities`, an empty project.
- Database-first: the entities and `ShopContext` are in EF Core Power Tools format (`Repository/efpt.config.json`). Regenerating overwrites manual edits, so change the database schema (and `Database/*.sql`) as well as the model, and put custom code in partial classes.
- Length limits on DTOs must match the database columns. User-facing validation messages are in English, defined in `DTOs/UserDTO.cs` and displayed by `readError` in `wwwroot/common.js`.

## Authentication

- Login issues a cookie holding the user ID; controllers read it with `User.GetUserId()`. Users can only access their own user record and orders, and an order's user, date and sum are set by the server.
- A new password, on registration or update, needs a zxcvbn score of at least 3 (of 0-4); otherwise `UserService` throws `WeakPasswordException` (400).
- Passwords are hashed with `PasswordHasher<User>`. `UserService.Login` treats a stored value of 20 characters or fewer as an old plain-text password and replaces it with a hash on successful login.

## Logging

NLog (`MyWebApi/nlog.config`) writes Info and above to `MyWebApi/logs/`, and emails errors when `ErrorEmail:To` is set. The mail password is the user secret `ErrorEmail:Password`; never put it in a file in the project. Log through `ILogger<T>` and never log passwords or email addresses.

## API conventions

- In `GET api/Products`, `position` is the 1-based page number and `skip` is the page size.
- Services return null for "not found" and throw `EmailTakenException` for a duplicate email (409); the repository also throws it when the unique index on email is violated.
- The pages keep the logged-in `UserDTO` in `sessionStorage` under `user`.
