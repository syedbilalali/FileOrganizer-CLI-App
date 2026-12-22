# Changelog

Notable changes to this project are recorded here.

## [Unreleased]

### Added

- Added a curated, case-insensitive Windows and cross-platform file-extension catalog with broad file categories, explicit compound-extension handling, and preservation of unknown extensions.
- Included extension and category in each read-only scan result and CLI output; classification uses file names only and does not inspect or execute file contents.
- Added deterministic tests for category coverage, normalization, compound suffixes, extensionless names, unknown extensions, and selected ambiguous mappings.
