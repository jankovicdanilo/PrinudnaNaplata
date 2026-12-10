# PrinudnaNaplata

Debt-collection case management app (cases, debtors, courts, clients, printing case documents).
Used by a small team at a real client, so data is personal: never put real names, JMBG or
database backups into code, tests, fixtures or commits.

## Layout
- `PrinudnaNaplata/` – .NET API (EF Core + Dapper, SQL Server, JWT). Not edited by Claude Code.
- `PrinudnaNaplata.Tests/` – backend tests. Not edited by Claude Code.
- `PrinudnaNaplata.Web/` – React frontend. This is where Claude Code works.
- `source/` – legacy Web Forms app, read-only reference. Never modify.

## Rules
- Work only inside `PrinudnaNaplata.Web/` and `.claude/`. If a task seems to need a backend change, stop and describe what is needed.
- Every frontend change comes with tests in the same change. Tests run with `npm test`, use no network and no real backend.
- Follow `.claude/architecture/instructions/api-conventions.md` for everything about calling the API.
- Reuse existing shared code (API client, hooks, components) before adding new files.
- UI text is in Serbian. Code, comments and commit messages are in English.
- Never commit `.env`, `.bak` files, `logs/` or build output.

## Workflow
- Branch names: `feature/PN-XX-short-description`. One concern per PR.
- Before a PR, run the `review-code` agent (and `review-claude-files` if `.claude/` changed).