## Feature: Create and edit debtors

Users can add a new debtor and edit an existing one from the debtors pages.
The form shows clear messages for validation errors and for a duplicate
debtor code, and after saving the user sees the debtor.

Before starting, read:
- [API conventions](.claude/architecture/instructions/api-conventions.md)
- `PrinudnaNaplata/Controllers/DebtorController.cs` (POST and PUT: 201/200 on success, 400 `VALIDATION_ERROR`, 409 `DUPLICATE_CODE`, 404 `INVALID_ID`)

- An "Add debtor" button on the debtors list opens the create form
- The debtor details page has an edit action using the same form
- Required fields are marked; the server's validation and duplicate-code messages are shown next to the form
- Tests are added in the same change
- `npm test` passes locally and in CI