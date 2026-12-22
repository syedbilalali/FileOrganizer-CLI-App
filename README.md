# AI File Organizer

AI File Organizer is a modular command-line application foundation targeting .NET 10 and C# 14. It configures hosting, dependency injection, configuration, JSON console logging, and a read-only drive scanner. Analyze, recommend, preview, organize, undo, and report workflows are not implemented yet.

## Architecture

The solution contains five application projects and three test projects:

- `FileOrganizer.Domain` contains domain concepts and has no project dependencies.
- `FileOrganizer.Application` contains application-level settings and use cases; it references only `FileOrganizer.Domain`.
- `FileOrganizer.Infrastructure` is reserved for filesystem and persistence adapters; it references `FileOrganizer.Application` and `FileOrganizer.Domain`.
- `FileOrganizer.AI` is reserved for AI adapters; it references `FileOrganizer.Application`.
- `FileOrganizer.Cli` is the composition root and references `Application`, `Infrastructure`, and `AI`.
- `FileOrganizer.UnitTests`, `FileOrganizer.IntegrationTests`, and `FileOrganizer.ArchitectureTests` contain separate test scopes.

NuGet versions are centrally managed in `Directory.Packages.props`. Shared framework, nullable, and language settings are in `Directory.Build.props`.

## CLI

Run from the repository root:

```powershell
dotnet run --project src/FileOrganizer.Cli -- --help
dotnet run --project src/FileOrganizer.Cli -- --version
dotnet run --project src/FileOrganizer.Cli -- health
dotnet run --project src/FileOrganizer.Cli -- scan C 2
```

The root help and version options, `health`, and the read-only `scan <drive> <depth>` command are implemented. Enter a drive letter such as `C` or `C:` and a non-negative maximum directory depth. Depth `0` scans files directly in the drive root; depth `1` also scans its immediate child directories. Scanning reports each file's full path, size, and last-modified timestamp; it does not modify files. Drives must exist and be ready. Reparse points are skipped, and inaccessible entries are reported through logs.

The following command names remain explicit placeholders and return exit code `2`; they do not perform their advertised workflows:

`analyze`, `recommend`, `preview`, `organize`, `undo`, `report`, `history`, and `config`.

## Configuration and logging

The host loads `appsettings.json` from the CLI application content root and binds the `FileOrganizer` section to `FileOrganizerOptions`. `DefaultScanPath` is unset by default so the application does not assume a drive exists. The `scan` command requires the user to name a drive explicitly and does not use this setting. Any future workflow using a configured path must validate it before use. Environment variables follow the standard .NET configuration convention, for example `FileOrganizer__DefaultScanPath`.

Console logs use JSON formatting with configured log levels. The terminal command presentation uses Spectre.Console.

## Packages

The CLI uses `Microsoft.Extensions.Hosting`, `Microsoft.Extensions.Options.ConfigurationExtensions`, `System.CommandLine`, and `Spectre.Console`. The test projects use `Microsoft.NET.Test.Sdk`, `xunit`, and `xunit.runner.visualstudio`. Versions are defined centrally. EF Core, SQLite, and AI provider packages are intentionally not included until those capabilities are implemented.

## Development

Use a .NET 10 SDK to build and test the solution:

```powershell
dotnet build FileOrganizer.sln
dotnet test FileOrganizer.sln
```

The tests are local and deterministic. Scanner tests use isolated temporary directories; no real-drive scan, file movement, destructive user-data test, external AI provider, or credential is required.

## Copilot agentic development

The repository includes scoped Copilot instructions, four role-specific agents, three reusable skills, prompt files, a pull-request template, and GitHub Actions CI. See [Copilot agentic development](docs/copilot-agentic-development.md) for supported Visual Studio usage and optional MCP safety guidance. MCP is not configured or required.

Available agents: architecture planner (read-only), .NET feature implementer, filesystem safety reviewer (read-only), and test engineer. Prompt files under `.github/prompts/` can be invoked in Copilot Chat with `#prompt:`. Skills under `.github/skills/` describe repeatable project workflows.

## Remaining implementation

Implement additional application use cases and domain models; validated path configuration for future workflows; filesystem safety abstractions beyond the initial read-only scanner; extension classification; recommendation and approval flows; safe movement and rollback; SQLite persistence and migrations; AI abstractions and provider implementations; reports; remaining command handlers; and corresponding tests and documentation. Commands must remain marked as unimplemented until their workflows are implemented and tested.
