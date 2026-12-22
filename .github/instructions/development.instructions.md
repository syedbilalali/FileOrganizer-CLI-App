---
applyTo: "**/*.cs"
---

# C# development

- Target .NET 10 and C# 14; keep nullable reference types enabled.
- Follow Clean Architecture and existing dependency boundaries.
- Use dependency injection, async I/O, and propagate `CancellationToken` through asynchronous workflows.
- Use records for immutable DTOs, structured logging through `ILogger`, and XML documentation for public APIs where appropriate.
- Keep methods focused; follow .NET naming conventions; avoid unnecessary abstractions and warning suppressions.
- Avoid blocking async work with `.Result` or `.Wait()`.
- Validate all filesystem paths and follow the repository's filesystem safety policies.
