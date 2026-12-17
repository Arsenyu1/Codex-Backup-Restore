# Changelog

## 1.3.0 — Safe restore

- Added a Close Codex / ChatGPT action with graceful shutdown and separate forced-close confirmation.
- Added JSON and JSONL validation to archive verification and pre-commit staging.
- Restore keeps target global JSON and imports project registration keys rather than old machine preferences.
- Existing archives remain supported; histories are replaced, not merged. Existing profile rollback remains available.
- Actual app startup compatibility must still be verified.

## 1.2.1 — ArsNet UI hotfix

- Rebuilt page layout and navigation to prevent blank content and clipping.
- Preserved page state and fixed profile refresh and busy-state reset.
- Added creator credit and Telegram link.
- Added Windows UI smoke tests and synthetic engine round-trip tests.


## 1.2.0 — Desktop Edition

- Added a Windows desktop GUI with Overview, Backup, Restore, Verify and Activity pages.
- Embedded the existing PowerShell/SQLite backup and restore engine into the application.
- Added automatic Codex profile discovery and manual profile selection.
- Added archive selection, SHA-256 handling and SQLite/ZIP validation.
- Added confirmation and rollback handling before replacing existing local Codex data.
- Added a GitHub Actions workflow to publish a self-contained Windows x64 executable.