# Battery Buzz

Logi Options+ plugin (C#, Logi Actions SDK) that alerts on low Bluetooth battery with a haptic
pulse on MX Master 4 plus a macOS banner.

## Rules

- Check the Logitech API in `docs/logi-sdk` (gitignored, fetch with the curl commands in the
  contributing skill). Do not guess. Use only documented `PluginApi`.
- No dependencies besides `LogiPluginApi` and the .NET base library. No network, no telemetry.
- Haptics only through SDK events. No HID++, no undocumented APIs.
- Shell out only with a full path, `ArgumentList` and `UseShellExecute = false`. Never build
  scripts by string concatenation (device names are attacker-controlled).
- Parse command output structurally (plist, JSON), never with grep-style text matching. The one
  exception is `pmset -g accps` (accessory batteries have no plist output): a single anchored
  pattern on the fixed line tail, covered by tests.
- Keep `src/BatteryBuzz.Core` free of any SDK reference so it stays testable without Options+.
- Event names live only in `HapticEvents.cs` and must match `eventMapping.yaml` exactly.
- UI strings and docs are English.

## Workflow

Branching, small commits, PRs and releases: `.claude/skills/contributing/SKILL.md`.

## Verify

```sh
dotnet test
dotnet build src/BatteryBuzzPlugin -c Release
```
