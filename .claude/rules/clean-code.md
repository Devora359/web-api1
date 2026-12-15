# Clean code

- Names say what a thing is or does, in correct English, without abbreviations. Booleans read as questions (`isActive`, `hasOrders`).
- A method does one thing at one level of abstraction. Split it when it needs comments to separate its steps.
- Use guard clauses and early returns instead of nested `if`s.
- Replace unexplained numbers and strings with named constants.
- Extract duplicated logic once it represents the same rule, not merely because it looks similar.
- Do not add abstractions, parameters or options that nothing uses yet.
- Comments explain why, not what. Delete commented-out code, unused `using`s, unused members and debug output.
- Never swallow an exception. Catch only what can be handled, as specifically as possible.
- Keep a change focused: do not rename or reformat unrelated code along the way.
