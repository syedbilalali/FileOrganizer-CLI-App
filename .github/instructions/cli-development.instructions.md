---
applyTo: "src/FileOrganizer.Cli/**/*.cs"
---

# CLI development

- Use System.CommandLine for command definitions, Spectre.Console for terminal presentation, and Microsoft.Extensions.Hosting for composition and dependency injection.
- Keep handlers thin: validate input, call application services, and present results. Keep business rules out of the CLI.
- Add descriptive help, appropriate validation, cancellation, and consistent exit behavior.
- Check the current command implementation before documenting or extending it. Many documented workflow commands are placeholders and return exit code 2.
- Any file-changing workflow must clearly preview intended operations and require approval unless a narrowly scoped automatic policy explicitly authorizes it. Preserve no-overwrite, no-delete, and recovery safeguards.
