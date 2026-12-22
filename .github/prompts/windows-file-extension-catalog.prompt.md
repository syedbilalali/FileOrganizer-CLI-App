Implement a comprehensive, curated Windows file-extension categorization feature, and include each discovered file’s category in the existing read-only scan output.

Before editing, inspect repository instructions, current scanner and CLI behavior, project references, tests, and docs. Preserve unrelated working-tree changes. Keep the scan command’s inputs limited to the existing drive name and depth; do not add required options or prompts.

## Scope and accuracy

Windows does not have a finite, authoritative list of every possible file extension: applications can define arbitrary extensions. Do not claim exhaustive support for every extension. Build a broad, documented catalog of common Windows and cross-platform extensions, and retain unknown extensions without failing.

Support these categories where they fit the existing architecture:
- Documents and e-books
- Images, audio, and video
- Archives and bundles
- Executables, installers, and software packages
- Scripts and source code
- Data, databases, and structured text
- Web files
- Email and calendar files
- Fonts
- Design, CAD, and 3D assets
- Disk images and virtual-machine files
- Backup and synchronization files
- Windows system and configuration files
- Shortcuts and link files
- Other/unknown

Include common examples such as PDF/Office/OpenDocument/text/e-book formats; image/audio/video formats; ZIP/7z/RAR/TAR/GZ; EXE/MSI/MSIX/app packages; scripts and programming languages; JSON/XML/YAML/CSV/SQLite; HTML/CSS; email formats; common font/design/CAD formats; ISO/VHD/VHDX; backup formats; and Windows system/configuration files. Treat this as a maintained, curated catalog, not a promise that every vendor-specific extension is covered.

## Classification behavior

- Use a single, discoverable catalog or registry; do not scatter extension lists across layers.
- Match extensions case-insensitively and normalize leading dots.
- Handle no extension, dotfiles, multiple dots, and compound extensions deliberately. Prefer the final meaningful extension, with explicit compound-extension mappings where needed (for example `.tar.gz`).
- Unknown extensions must be preserved and categorized as Other/unknown.
- Resolve ambiguous extensions deliberately and document the chosen category.
- Classification must use filename/extension metadata only; do not open or inspect file contents.
- Classifying executable, installer, script, shortcut, or system-file extensions is descriptive only. Never execute, load, or launch files.
- Keep scanning read-only. Do not change file movement, deletion, overwrite, approval, or rollback behavior.

## Architecture and implementation

- Preserve the repository’s Clean Architecture and existing .NET 10/C# 14 patterns.
- Place the category model and classification logic in the layer that best fits after inspecting existing code; keep it independent of filesystem and CLI frameworks.
- Integrate classification into the existing scanner result and CLI output without changing the scan inputs.
- Keep nullable safety, asynchronous patterns, cancellation, and existing error handling.
- Do not add packages or unrelated features.

## Tests and documentation

Add focused deterministic tests for:
- Representative extensions from every category.
- Upper/lower-case and leading-dot normalization.
- Compound extensions and multiple-dot filenames.
- Dotfiles and files with no extension.
- Unknown extensions being retained as Other/unknown.
- Ambiguous mappings and any precedence rules.
- Scan output showing the computed category without modifying files.

Use temporary test directories only. Never scan or alter a real user drive in tests. Update the README with the actual categories and supported catalog policy; avoid claiming exhaustive coverage.

## Validation and completion

Run the narrowest relevant tests, then build and test the solution sequentially. Review the final diff for architecture violations, duplicate mappings, unsafe file execution/content reads, unrelated changes, and documentation claims that exceed implementation.

Report the files changed, the catalog’s scope and limitations, and exact build/test results. Do not claim completion if validation fails.