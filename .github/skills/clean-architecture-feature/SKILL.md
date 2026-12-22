---
name: clean-architecture-feature
description: Use when implementing a feature across domain, application, infrastructure, AI, CLI, and test layers.
---

# Implement a Clean Architecture feature

1. Read repository-wide instructions and the relevant code, tests, and docs. Confirm what exists versus what is still a placeholder.
2. Identify the use case and owning layer. Keep domain policy independent of infrastructure, AI providers, and CLI frameworks.
3. Define or reuse the smallest necessary application boundary. Implement adapters in Infrastructure or AI; keep CLI as composition and presentation.
4. Avoid new packages and abstractions unless the feature requires them. Keep public APIs nullable-safe and propagate cancellation through asynchronous I/O.
5. Add focused tests at the owning layer, plus integration/architecture coverage only when a boundary or cross-layer behavior changes.
6. Update documentation only for behavior now implemented; never promote planned features to completed status.
7. Run relevant tests and the narrowest build. Check dependency direction, safety, and the final diff; report exact validation results and remaining work.
