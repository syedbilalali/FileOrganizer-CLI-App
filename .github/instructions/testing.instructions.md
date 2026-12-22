---
applyTo: "tests/**/*.cs"
---

# Testing

- Use xUnit and prefer focused, deterministic tests.
- Use temporary directories for filesystem tests; never target a real user drive.
- Cover relevant success, invalid-input, missing/inaccessible entry, conflict, cancellation, interruption, and rollback behavior.
- Mock external AI services. Tests must not require external credentials or network access.
- Run `dotnet test` with the narrowest useful project or test filter; do not run builds/tests concurrently against shared outputs.
