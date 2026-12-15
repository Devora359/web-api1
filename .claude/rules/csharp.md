---
paths:
  - "**/*.cs"
---

# C# rules

## Style
- Follow `.editorconfig`: explicit types rather than `var`, block-scoped namespaces, Allman braces.
- PascalCase for types, methods and public members; camelCase for parameters and locals; `I` prefix for interfaces.
- One public type per file, named after the file. Related DTO records may share a file.

## Layers
- Controllers only handle HTTP: read the request, call one service, choose a status code. No business logic or `ShopContext`.
- Services hold business rules and map entities to DTOs in `Mapping.cs`. They know nothing about HTTP.
- Repositories only access data. No business rules and no DTOs.
- Depend on interfaces through the constructor and register them in `Program.cs`. Never create a service or repository with `new`.

## Async and null
- Use `async`/`await` all the way through. Never use `.Result` or `.Wait()`, and never pass an un-awaited `Task` to `Ok()`.
- Return type `T?` means "may be missing", and the caller must handle null. Do not silence warnings with `!` unless null is impossible; say why if it is not obvious.

## Data
- Filter, sort and page in the database query, before `ToListAsync()`.
- Load related data with `Include` or one batch query, never with a query inside a loop.
- Validate input with attributes on the DTO, not with `if`s in the controller.
