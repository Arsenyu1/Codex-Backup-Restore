# Codex Backup & Restore Desktop v1.3.0 — ArsNet

- Overview: Close Codex / ChatGPT in the current Windows session, with graceful close first and explicit confirmation before force termination.
- Archive verification: SHA-256, ZIP paths, SQLite integrity, project/chat associations and JSON/JSONL syntax.
- Restore retains the target global JSON configuration and imports selected project settings. Old machine-specific preferences are not imported.
- Existing profile rollback remains available; histories are replaced, not merged.
- Old backup format remains supported; a valid archive does not prove app-version compatibility.

Before restoring, start and close the new Codex installation, preserve the original archive, run Verify, then Restore. Retain the rollback folder until the app launches and projects/chats are confirmed.

Download the Windows x64 executable or ZIP, and compare the SHA-256 against the release checksum.
