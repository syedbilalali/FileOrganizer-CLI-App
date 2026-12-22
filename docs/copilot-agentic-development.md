# Copilot agentic development

This repository includes reusable Copilot instructions, custom agents, skills, and prompt files. Treat generated changes as proposals: review the diff, particularly any filesystem-facing behavior.

## Visual Studio

The formats in this repository are documented for current GitHub Copilot support in Visual Studio:

- Repository-wide guidance: `.github/copilot-instructions.md`.
- Scoped instructions: `.github/instructions/*.instructions.md`, using YAML front matter with `applyTo`. Enable custom instructions in **Tools > Options > GitHub > Copilot > Copilot Chat** if needed.
- Custom agents: `.github/agents/*.agent.md`. Choose one in the Copilot Chat agent picker. Agents without a `tools` allowlist rely on their role instructions; review tool availability and approvals in the UI.
- Skills: `.github/skills/<skill-name>/SKILL.md`. Skills follow the Agent Skills `SKILL.md` format and are discoverable through the Skills UI in supported Visual Studio versions.
- Prompt files: `.github/prompts/*.prompt.md`. In Copilot Chat, use `#prompt:` or the add-context control to invoke one.

Feature availability depends on the installed Visual Studio version and Copilot configuration. For current prerequisites and UI steps, see [custom agents](https://learn.microsoft.com/visualstudio/ide/copilot-specialized-agents?view=visualstudio), [instructions and prompts](https://learn.microsoft.com/visualstudio/ide/copilot-chat-context?view=visualstudio), and [Agent Skills](https://learn.microsoft.com/visualstudio/ide/copilot-agent-skills?view=visualstudio).

## Optional MCP servers

MCP is not needed for repository build, tests, CI, or normal agent use. No MCP server is preconfigured by this repository.

Visual Studio supports MCP configuration from several locations, including the per-user `%USERPROFILE%\.mcp.json`, solution-specific `.vs\mcp.json`, repository-root `.mcp.json`, and `.vscode\mcp.json`. Other IDEs may use a different location or schema; follow the official documentation for the IDE and server you choose rather than copying configuration blindly. See [Use MCP servers in Visual Studio](https://learn.microsoft.com/visualstudio/ide/mcp-servers?view=visualstudio).

Before enabling a server, verify its source, publisher, requested tools, data access, and required permissions. Enable only tools needed for the task and keep confirmation prompts active. Prefer user-local configuration for personal credentials. Do not commit tokens, credentials, private endpoints, or personal server configuration. Do not send file contents to external services without explicit user consent. Treat MCP tools as privileged code that can read or modify data; do not grant broad access to user drives.

For Visual Studio Code, consult the current [MCP server documentation](https://code.visualstudio.com/docs/copilot/chat/mcp-servers) for its supported workspace configuration and approval behavior; this repository intentionally does not include an IDE-specific MCP server file.
