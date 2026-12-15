---
paths:
  - "**/wwwroot/**"
---

# Frontend rules

- Use `const` by default, `let` only when the value changes, and never `var`. Compare with `===`.
- Use `async`/`await` with `try`/`catch` around `fetch`, and check `response.ok`.
- Get error text from `readError` in `common.js`. Put code shared by several pages in that file.
- Property names match the API's camelCase JSON (`firstName`, `lastName`).
- Insert data from users or the server with `textContent`, never `innerHTML`.
- Never store passwords in `sessionStorage` or `localStorage`.
- Messages shown to users are in English; page labels and buttons are in Hebrew. Element `id`s are unique within a page.
