# Contributing

1. Branch from `main` (`feat/...`, `fix/...`, `docs/...`).
2. Keep commits small, with an imperative subject under 72 characters.
3. Run `dotnet test` and `dotnet build src/BatteryBuzzPlugin -c Release` before opening a PR.
4. Update `CHANGELOG.md` under Unreleased.

Project rules: no dependencies besides `LogiPluginApi`, no network access, haptics only through
SDK events, no shell scripts built from strings, and `src/BatteryBuzz.Core` stays free of SDK
references so it can be tested without Options+. Details for releases are in
`.claude/skills/contributing/SKILL.md`.
