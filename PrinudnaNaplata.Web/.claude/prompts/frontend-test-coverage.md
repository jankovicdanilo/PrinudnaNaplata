## Feature: Frontend test coverage

I want automated tests for the existing frontend, so that CI catches
regressions. Tests run with `npm test`, need no network and no real
backend, and must pass in CI.

Before starting, read:
- [API conventions](.claude/architecture/instructions/api-conventions.md)

- API client: success and error responses are handled as the conventions
  describe (envelope and its exceptions), and a missing API address never
  results in a request to an "undefined…" URL
- Auth: after login the user stays logged in across a page reload, logout
  clears the session, "remember me" is respected, and a missing or
  rejected token (401) sends the user to the login page
- Pages: each main page (cases, case details, debtors, printing) has tests
  for its loading, empty and error states
- Case details: loading a case, editing and saving it, and the success
  and error messages
- Tests are added in the same change as any code they require changes to
- `npm test` passes locally and in the CI workflow