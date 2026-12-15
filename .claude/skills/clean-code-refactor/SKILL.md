---
name: clean-code-refactor
description: Refactor code in this project to follow its clean code rules without changing behavior. Use when the user asks to clean up, tidy, simplify or refactor code.
argument-hint: "[file or folder]"
---

# Clean code refactor

Refactor `$ARGUMENTS`. If it is empty, use the findings of the latest review in this conversation, or ask which files to clean.

1. Read `.claude/rules/clean-code.md`, plus `csharp.md` for C# files and `frontend.md` for files in `wwwroot`.
2. Read the target files and find every use of the members you plan to change.
3. Make small changes, one kind at a time: remove dead code, improve names, extract methods, move logic to the right layer.
4. From the solution root (the folder containing `MyWebApi.slnx`), run `dotnet build MyWebApi.slnx`. It must finish with no errors and no new warnings.
5. Run `dotnet test MyWebApi.slnx`. If you touched logic that the tests do not cover, such as controllers, also run the app and call the affected endpoints.

Limits:

- Keep behavior the same, including routes, JSON property names, status codes and the database schema. If you find a bug, or a cleanup needs one of these to change, report it and ask first.
- Do not edit generated code in `Repository/Models/`.
- Do not reformat files outside the target.

Finish with a short summary in the user's language: what changed and why, what you checked, and what you left alone.
