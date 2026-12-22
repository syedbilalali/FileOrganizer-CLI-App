---
name: adding-cli-command
description: Use when adding or changing a System.CommandLine command, option, validation rule, or terminal interaction.
---

# Add a CLI command

1. Inspect the current `System.CommandLine` version, `Program.cs`, command registration patterns, and application use cases. Do not assume a documented command name is implemented.
2. Keep the command handler thin: parse and validate CLI input, call an application service, and format the result with Spectre.Console.
3. Add only options required by the use case. Provide descriptive help, deterministic validation, cancellation where supported, and consistent exit behavior.
4. Keep business rules out of the composition root and preserve project dependency direction.
5. For any file-changing operation, preview the intended changes and require approval; preserve collision and rollback protections.
6. Add focused tests at the appropriate layer and update CLI documentation with examples that match the actual implementation.
7. Run the targeted tests and build the CLI project. Report unimplemented workflows honestly.
