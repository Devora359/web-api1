---
name: clean-code-review
description: Review code in this project for clean code problems and report them without changing anything. Use when the user asks to check code quality, find code smells, or asks whether the code is clean.
argument-hint: "[file or folder]"
---

# Clean code review

Review `$ARGUMENTS`. If it is empty, review the files changed in this conversation, or the whole solution if there are none. Do not edit any files.

1. Read `.claude/rules/clean-code.md`, plus `csharp.md` for C# files and `frontend.md` for files in `wwwroot`.
2. Read each file in full, along with the code that calls it when that affects the finding.
3. Skip generated code: `Repository/Models/` (except handwritten partial classes), `bin/` and `obj/`.
4. Check every finding against the code before reporting it. Leave out matters of taste that no rule covers.

Report in the user's language, most important first:

- **Bugs**: code that behaves incorrectly.
- **Should fix**: broken layering, duplication, long or unclear methods, missing error handling.
- **Minor**: names, dead code, comments.

For each finding give a link to the file and line, the problem in one sentence, and the suggested fix. If the code is clean, say so instead of inventing findings. End by offering to fix the findings with `/clean-code-refactor`.
