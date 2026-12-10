# API conventions

## Calling the API
- Base URL comes from an environment variable and must include `/api`, e.g. `https://localhost:7206/api`.
  If it is missing, fail with a clear error. Never request an `undefined/...` URL.
- All requests go through the shared API client. Pages never call `fetch` directly.
- Every endpoint needs `Authorization: Bearer <token>`, except: login, forgot password,
  reset password with token.
- JSON is camelCase. Field names are Serbian and follow the database (`partijaID`, `duznikID`,
  `klijentID`, `iznosDuga`, `advTarifa`, `trenutniDug`, ...).
- Dates are ISO strings without time zone (`2013-03-18T00:00:00`). Amounts are plain numbers.

## Responses
- Most endpoints return an envelope: `{ data, success, message, errorCode, errors }`.
  Read the result from `data`. On failure show `message`; use `errorCode` for logic
  (e.g. `INVALID_ID`, `CASE_NOT_FOUND`, `TEMPLATE_NOT_FOUND`).
- Exceptions to the envelope:
    - Login returns the payload directly (`token`, `username`, `roles`, ...). A failed login is
      `401` with a plain message string.
    - Forgot password returns `{ message }`.
    - Change/reset password failures are `400` with `{ message, errors }`.
    - Unexpected server errors are `500` with `{ message }`.
- `401` means the token is missing, invalid or expired.
- `403` means the user lacks the role (e.g. resetting another user's password needs `Administratori`).

## Rules from the backend that the UI must respect
- `trenutniDug` (current debt) is calculated by the API. Never calculate it in the UI.
- Updating a case sends the whole case. The API keeps columns the form does not edit
  (`primioDana`, `poravnanjeDatum`, `presudaDatum`, `platio`, `storniran`, `poslatNaBlagajnu`).
- List endpoints are paged (`pageNumber`, `pageSize`) and return the total count with the items.
  Filters are query parameters.

## Endpoints in use
- `POST /api/auth/login`, `POST /api/auth/forgotPassword`, `PUT /api/auth/resetPasswordWithToken`
- `PUT /api/auth/changePassword`, `PUT /api/auth/resetPassword` (admin)
- `GET /api/case`, `GET /api/case/{id}`, `PUT /api/case`
- `GET /api/debtor`, `GET /api/debtor/{id}`
- `GET /api/court`, `GET /api/client`
- Case printing: see `CasePrintController` for the exact routes.

## CORS
The API allows the dev origins on ports 5173, 5174, 5500 and 5501.