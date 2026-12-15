---
name: write-tests
description: Write and run automated tests for this project with xUnit and Moq. Use when the user asks to add tests, test a service or controller, cover a bug with a test, or run the tests.
argument-hint: "[file, class or behavior]"
---

# Write tests

Write tests for `$ARGUMENTS`. If it is empty, test the code changed in this conversation, or ask what to test if there is none. If the user only asked to run the tests, do step 5 and report.

1. Read `.claude/rules/clean-code.md` and `csharp.md`; they apply to test code too.
2. Use the existing `Tests/` project: `Tests/Services` for services and `Tests/Repositories` for repositories. Follow the style of the tests already there.
3. Read the code under test and list its behaviors: the normal case, each exception or null result, and the values on both sides of every limit.
4. Write one test per behavior, following the rules below.
5. Run `dotnet test MyWebApi.slnx`. For each new test, make sure it can fail: break the behavior it covers, see it fail, and restore the code.

## What to test

- **Services** first, since they hold the business rules. Mock the repository interfaces. Use the real `PasswordHasher<User>` and `StromgPassUserService`, which have no external dependencies.
- **Controllers** only for what they decide: status codes and access to another user's data. Mock the service interface.
- **DTO validation** with `Validator.TryValidateObject`. The attributes are on record constructor parameters, which it does not read, so test them through an HTTP request instead if they matter.
- **Repositories** for queries, saving and database constraints. Inherit from `RepositoryTestBase` in `Tests/Repositories`, which runs each test in a transaction on the separate database `API_project359_Tests`. Never use `API_project359`.

## Rules

- Name tests `Method_Situation_Result`, for example `AddUser_WeakPassword_ThrowsWeakPasswordException`.
- Separate arrange, act and assert with blank lines. Put no `if`s or loops in a test; use `[Theory]` for several inputs.
- Put tests in a file named after the class, such as `UserServiceTests.cs`. Tests must not depend on each other or on their order.
- Assert on results and on what is saved, not on private details.
- Never change a test only to make it pass. If it reveals a bug, report it and ask before changing the behavior.

Finish with a short summary in the user's language: what is covered, the test results, bugs found, and what is not covered.
