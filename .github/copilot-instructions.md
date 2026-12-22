# Copilot instructions — AI File Organizer

This repository is a .NET 10 / C# 14 CLI foundation. Consult the README for current implemented behavior; do not treat planned capabilities or CLI placeholders as implemented.

## Architecture and conventions

- Preserve Clean Architecture: Domain has no infrastructure, provider, or CLI dependencies; Application owns use cases and abstractions; Infrastructure and AI implement adapters; CLI is the composition root.
- Follow existing patterns, nullable reference types, async I/O, cancellation, dependency injection, and centrally managed package versions. Avoid unnecessary packages and unrelated changes.
- Inspect relevant code, tests, and documentation before implementation. Add focused deterministic tests and update directly related documentation.

## Configuration and filesystem safety

- `DefaultScanPath` is optional and unset by default. Never assume a drive exists; normalize and validate a configured path before use.
- Scanning must remain read-only. Do not follow symbolic links or reparse points by default.
- Never automatically delete or overwrite files. Require approval for modifications unless a narrowly scoped automatic policy explicitly authorizes them.
- Validate path boundaries and AI recommendations; detect destination conflicts; preserve operation records, verification, interruption recovery, and rollback. AI must never execute filesystem operations.
- Do not send document contents to external AI providers without explicit user consent. Never store full document contents in persistence.
- Handle inaccessible entries, cancellation, and failures explicitly; do not hide errors behind success-shaped fallbacks.

## Completion

Make the smallest complete change. Verify the relevant tests and build, preserve unrelated work, and report exact validation results and remaining limitations. Never describe a placeholder or planned feature as complete.
